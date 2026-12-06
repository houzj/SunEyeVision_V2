
void FUN_1801cd1c0(undefined8 *param_1,longlong param_2,undefined1 param_3)

{
  undefined8 *puVar1;
  undefined8 local_res8;
  
  if (8 < (longlong)(param_2 - (longlong)param_1 & 0xfffffffffffffff8U)) {
    puVar1 = (undefined8 *)(param_2 + -8);
    do {
      local_res8 = *puVar1;
      *puVar1 = *param_1;
      FUN_1801cabf0(param_1,0,(longlong)puVar1 - (longlong)param_1 >> 3,&local_res8,param_3);
      puVar1 = puVar1 + -1;
    } while (8 < (longlong)((8 - (longlong)param_1) + (longlong)puVar1 & 0xfffffffffffffff8U));
  }
  return;
}

