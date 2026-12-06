
undefined8 * FUN_180032530(undefined8 *param_1,longlong param_2)

{
  char cVar1;
  longlong lVar2;
  undefined2 *puVar3;
  
  *param_1 = 0;
  param_1[1] = 0;
  param_1[2] = 0;
  cVar1 = FUN_180035580();
  if (cVar1 != '\0') {
    if (param_2 != 0) {
      puVar3 = (undefined2 *)*param_1;
      for (lVar2 = param_2; lVar2 != 0; lVar2 = lVar2 + -1) {
        *puVar3 = 0;
        puVar3 = puVar3 + 1;
      }
    }
    param_1[1] = param_1[1] + param_2 * 2;
  }
  return param_1;
}

