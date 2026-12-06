
void FUN_18008db90(undefined8 *param_1,ulonglong param_2)

{
  undefined8 *puVar1;
  void *pvVar2;
  undefined8 *puVar3;
  ulonglong uVar4;
  undefined1 local_res10 [8];
  
  pvVar2 = (void *)0x0;
  if ((param_2 != 0) &&
     ((0x7ffffffffffffff < param_2 || (pvVar2 = operator_new(param_2 << 5), pvVar2 == (void *)0x0)))
     ) {
                    /* WARNING: Subroutine does not return */
    std::_Xbad_alloc();
  }
  FUN_18008e290(*param_1,param_1[1],pvVar2,local_res10,0,local_res10[0]);
  puVar3 = (undefined8 *)*param_1;
  puVar1 = (undefined8 *)param_1[1];
  uVar4 = (longlong)puVar1 - (longlong)puVar3;
  if (puVar3 != (undefined8 *)0x0) {
    for (; puVar3 != puVar1; puVar3 = puVar3 + 4) {
      if (0xf < (ulonglong)puVar3[3]) {
        operator_delete((void *)*puVar3);
      }
      puVar3[3] = 0xf;
      puVar3[2] = 0;
      *(undefined1 *)puVar3 = 0;
    }
    operator_delete((void *)*param_1);
  }
  *param_1 = pvVar2;
  param_1[2] = (void *)(param_2 * 0x20 + (longlong)pvVar2);
  param_1[1] = (uVar4 & 0xffffffffffffffe0) + (longlong)pvVar2;
  return;
}

