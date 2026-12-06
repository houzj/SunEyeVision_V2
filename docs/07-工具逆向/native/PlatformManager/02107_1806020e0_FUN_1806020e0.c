
undefined8 FUN_1806020e0(longlong *param_1,undefined8 param_2,undefined8 param_3)

{
  longlong lVar1;
  undefined8 uVar2;
  
  uVar2 = 0;
  lVar1 = _beginthreadex(0,0,param_2,param_3,0,0);
  *param_1 = lVar1;
  if (lVar1 == 0) {
    uVar2 = 0xe0000016;
  }
  return uVar2;
}

