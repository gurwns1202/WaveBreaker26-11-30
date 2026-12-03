using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class BibleController : MonoBehaviour
{
    // 성경 프리펩
    [SerializeField] private GameObject _weaponPrepab;
    
    //중심으로부터 얼만큼 떨어질것인지에 대한 반지름 값
    [SerializeField] private float _radius = 2.5f;
    
    //공전 속도
    [SerializeField] private float _rotateSpeed = 180f;
    
    private List<Transform> _bibles =  new List<Transform>();
        
    //공전 기준 Angle
    private float _currentAngle;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
            AddBible();
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            AddBible();
        }
        //시계 방향으로 회전 -=, 반시계 방향으로 회전 +=
        _currentAngle -= _rotateSpeed * Time.deltaTime;
        if (_currentAngle <= -360f)
            _currentAngle += 360f;
            
            //바이블 오브젝트를 나눌 각도
            float _angleStep = 360f / _bibles.Count;
            
            //성경공전
            for (int i = 0; i < _bibles.Count; i++)
            {
                float anglesDeg = _currentAngle + (i * _angleStep);
                //각도 * Mathf.Deg2Rad = 라디안값
                float angleRad = anglesDeg * Mathf.Deg2Rad;

                // Mathf.cos(Radian)은 cos 값을 반환하고 cos = x/r이기 때문에 r을 곱하면 x값이 나온다
                // Mathf.cos(Radian)은 cos 값을 반환하고 cos = y/r이기 때문에 r을 곱하면 y값이 나온다
                Vector2 Offset = new Vector2(Mathf.Cos(angleRad), Mathf.Sin(angleRad)) * _radius;
                _bibles[i].position = new Vector3(transform.position.x + Offset.x, transform.position.y + Offset.y,
                    transform.position.z);
            }
    }

    public void AddBible()
    {
        GameObject newbible = Instantiate(_weaponPrepab);
        newbible.transform.position = transform.position;
        _bibles.Add(newbible.transform);
    }
    //공전 궤도
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, _radius);
    }
}
