
undefined1 * FUN_180170310(undefined1 *param_1,int *param_2,undefined8 param_3)

{
  longlong lVar1;
  longlong lVar2;
  longlong lVar3;
  
  lVar3 = 0;
  *(undefined8 *)(param_1 + 0x18) = 0xf;
  *(undefined8 *)(param_1 + 0x10) = 0;
  *param_1 = 0;
  lVar1 = *(longlong *)(param_2 + 2);
  lVar2 = lVar3;
  if (lVar1 != 0) {
    lVar3 = lVar1 + 8;
    lVar2 = lVar1 + ((longlong)*param_2 + 2) * 4;
  }
  FUN_180170240(lVar3,lVar2,param_3,param_1,1,0xfffffffffffffffe);
  return param_1;
}

