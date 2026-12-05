
void FUN_18014eef0(undefined8 *param_1,longlong *param_2)

{
  void *_Dst;
  size_t _Size;
  
  _Dst = (void *)*param_2;
  _Size = (param_1[1] * 2 >> 1) * 2;
  memmove(_Dst,(void *)*param_1,_Size);
  *param_2 = (longlong)(_Size + (longlong)_Dst);
  return;
}

