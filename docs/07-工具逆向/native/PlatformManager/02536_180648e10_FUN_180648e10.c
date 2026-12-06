
/* WARNING: Removing unreachable block (ram,0x000180648e92) */
/* WARNING: Removing unreachable block (ram,0x000180648e98) */

undefined8 *
FUN_180648e10(undefined8 *param_1,ulonglong *param_2,undefined8 *param_3,undefined8 *param_4,
             undefined8 *param_5,undefined4 *param_6)

{
  undefined8 *puVar1;
  undefined8 uVar2;
  undefined8 *puVar3;
  undefined8 uStack_58;
  longlong lStack_50;
  ulonglong auStack_48 [2];
  ulonglong uStack_38;
  ulonglong uStack_30;
  
  uVar2 = 0xfffffffffffffffe;
  *(undefined4 *)(param_1 + 1) = 1;
  *(undefined4 *)((longlong)param_1 + 0xc) = 1;
  *param_1 = &UNK_1807e4a98;
  puVar1 = param_1 + 2;
  if (puVar1 != (undefined8 *)0x0) {
    lStack_50 = param_5[1];
    uStack_58 = *param_5;
    if (lStack_50 != 0) {
      LOCK();
      *(int *)(lStack_50 + 0xc) = *(int *)(lStack_50 + 0xc) + 1;
      UNLOCK();
    }
    uStack_30 = 0xf;
    uStack_38 = 0;
    auStack_48[0] = auStack_48[0] & 0xffffffffffffff00;
    puVar3 = puVar1;
    if (param_2[3] < 0x10) {
      if (param_2[2] != 0xffffffffffffffff) {
        memmove(auStack_48,param_2);
      }
    }
    else {
      auStack_48[0] = *param_2;
      *param_2 = 0;
    }
    uStack_38 = param_2[2];
    uStack_30 = param_2[3];
    param_2[3] = 0xf;
    param_2[2] = 0;
    *(undefined1 *)param_2 = 0;
    FUN_180649b00(puVar1,auStack_48,*param_3,*param_4,&uStack_58,*param_6,uVar2,puVar3);
  }
  return param_1;
}

