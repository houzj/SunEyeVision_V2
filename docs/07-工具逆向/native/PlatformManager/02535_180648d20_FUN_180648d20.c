
undefined8 *
FUN_180648d20(undefined8 *param_1,ulonglong *param_2,undefined8 *param_3,undefined8 *param_4)

{
  undefined8 *puVar1;
  undefined8 uVar2;
  undefined8 *puVar3;
  ulonglong auStack_38 [2];
  ulonglong uStack_28;
  ulonglong uStack_20;
  
  uVar2 = 0xfffffffffffffffe;
  *(undefined4 *)(param_1 + 1) = 1;
  *(undefined4 *)((longlong)param_1 + 0xc) = 1;
  *param_1 = &UNK_1807e4478;
  puVar1 = param_1 + 2;
  if (puVar1 != (undefined8 *)0x0) {
    uStack_20 = 0xf;
    uStack_28 = 0;
    auStack_38[0] = auStack_38[0] & 0xffffffffffffff00;
    puVar3 = puVar1;
    if (param_2[3] < 0x10) {
      if (param_2[2] != 0xffffffffffffffff) {
        memmove(auStack_38);
      }
    }
    else {
      auStack_38[0] = *param_2;
      *param_2 = 0;
    }
    uStack_28 = param_2[2];
    uStack_20 = param_2[3];
    param_2[3] = 0xf;
    param_2[2] = 0;
    *(undefined1 *)param_2 = 0;
    FUN_180649a40(puVar1,auStack_38,*param_3,*param_4,uVar2,puVar3);
  }
  return param_1;
}

