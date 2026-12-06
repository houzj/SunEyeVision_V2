
undefined2 * FUN_180583510(undefined2 *param_1,undefined8 param_2,short *param_3)

{
  undefined8 uVar1;
  longlong lVar2;
  
  lVar2 = 0;
  if (*param_3 != 0) {
    lVar2 = -1;
    do {
      lVar2 = lVar2 + 1;
    } while (param_3[lVar2] != 0);
  }
  uVar1 = FUN_180582390(param_2,param_3,lVar2,param_2,0);
  *(undefined8 *)(param_1 + 0xc) = 7;
  *(undefined8 *)(param_1 + 8) = 0;
  *param_1 = 0;
  FUN_180582320(param_1,uVar1);
  return param_1;
}

