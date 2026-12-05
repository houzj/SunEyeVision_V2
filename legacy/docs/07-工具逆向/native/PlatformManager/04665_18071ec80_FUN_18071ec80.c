
void FUN_18071ec80(undefined8 *param_1,longlong param_2,undefined1 param_3)

{
  undefined8 *puVar1;
  undefined8 uStackX_8;
  
  if (8 < (longlong)(param_2 - (longlong)param_1 & 0xfffffffffffffff8U)) {
    puVar1 = (undefined8 *)(param_2 + -8);
    do {
      uStackX_8 = *puVar1;
      *puVar1 = *param_1;
      FUN_18071c6b0(param_1,0,(longlong)puVar1 - (longlong)param_1 >> 3,&uStackX_8,param_3);
      puVar1 = puVar1 + -1;
    } while (8 < (longlong)((8 - (longlong)param_1) + (longlong)puVar1 & 0xfffffffffffffff8U));
  }
  return;
}

