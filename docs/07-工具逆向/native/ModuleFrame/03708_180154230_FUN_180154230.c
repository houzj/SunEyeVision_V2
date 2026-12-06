
void FUN_180154230(undefined8 *param_1,longlong param_2)

{
  void *_Src;
  ulonglong uVar1;
  undefined8 uVar2;
  
  uVar1 = *(ulonglong *)(param_2 + 0x10);
  uVar2 = *(undefined8 *)(param_2 + 0x18);
  _Src = (void *)(param_2 + 0x20);
  if (*(void **)(param_2 + 8) == _Src) {
    param_1[3] = uVar2;
    param_1[1] = param_1 + 4;
    memmove(param_1 + 4,_Src,param_2 + 0x20 + (uVar1 - (longlong)_Src));
  }
  else {
    param_1[1] = *(void **)(param_2 + 8);
    param_1[3] = uVar2;
    *(void **)(param_2 + 8) = _Src;
    *(undefined8 *)(param_2 + 0x18) = 0;
  }
  if ((ulonglong)param_1[3] < uVar1) {
    (**(code **)*param_1)(param_1,uVar1);
  }
  param_1[2] = uVar1;
  return;
}

