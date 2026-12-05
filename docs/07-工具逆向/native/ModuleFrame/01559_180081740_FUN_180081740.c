
longlong * FUN_180081740(undefined8 *param_1,longlong *param_2,longlong *param_3)

{
  longlong lVar1;
  longlong lVar2;
  
  lVar2 = FUN_180081c40(param_1,param_3 + 2);
  lVar1 = param_1[2];
  if (*(longlong **)(lVar1 + 8 + lVar2 * 0x10) == param_3) {
    if (*(longlong **)(lVar1 + lVar2 * 0x10) == param_3) {
      *(undefined8 *)(lVar1 + lVar2 * 0x10) = *param_1;
      *(undefined8 *)(param_1[2] + 8 + lVar2 * 0x10) = *param_1;
    }
    else {
      *(longlong *)(lVar1 + 8 + lVar2 * 0x10) = param_3[1];
    }
  }
  else if (*(longlong **)(lVar1 + lVar2 * 0x10) == param_3) {
    *(longlong *)(lVar1 + lVar2 * 0x10) = *param_3;
  }
  lVar1 = *param_3;
  *(longlong *)param_3[1] = lVar1;
  *(longlong *)(*param_3 + 8) = param_3[1];
  param_1[1] = param_1[1] + -1;
  operator_delete(param_3);
  *param_2 = lVar1;
  return param_2;
}

