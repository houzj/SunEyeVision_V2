
void FUN_18064ead0(undefined8 *param_1,longlong *param_2)

{
  longlong lVar1;
  longlong lVar2;
  
  lVar1 = *param_2;
  lVar2 = (param_1[1] * 2 >> 1) * 2;
  memmove(lVar1,*param_1,lVar2);
  *param_2 = lVar2 + lVar1;
  return;
}

