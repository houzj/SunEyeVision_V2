
undefined8 * FUN_1800321e0(undefined8 *param_1,longlong *param_2)

{
  size_t _Size;
  char cVar1;
  void *pvVar2;
  
  *param_1 = 0;
  param_1[1] = 0;
  param_1[2] = 0;
  cVar1 = FUN_180035470(param_1,param_2[1] - *param_2 >> 3);
  if (cVar1 != '\0') {
    _Size = (param_2[1] - *param_2 >> 3) * 8;
    pvVar2 = memmove((void *)*param_1,(void *)*param_2,_Size);
    param_1[1] = (void *)((longlong)pvVar2 + _Size);
  }
  return param_1;
}

