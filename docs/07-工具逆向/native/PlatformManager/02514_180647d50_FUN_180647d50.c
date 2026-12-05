
undefined8 * FUN_180647d50(undefined8 *param_1,ulonglong *param_2,undefined4 *param_3)

{
  longlong lVar1;
  undefined8 uVar2;
  undefined4 uVar3;
  undefined8 uVar4;
  ulonglong auStack_58 [2];
  ulonglong uStack_48;
  ulonglong uStack_40;
  undefined1 auStack_38 [16];
  undefined8 uStack_28;
  undefined8 uStack_20;
  
  uVar4 = 0xfffffffffffffffe;
  uVar2 = 0;
  uVar3 = 0;
  lVar1 = __2_YAPEAX_K_Z(0x90);
  if (lVar1 != 0) {
    uStack_20 = 0xf;
    uStack_28 = 0;
    auStack_38[0] = 0;
    FUN_180577de0(auStack_38,&UNK_1807c913c,-(UNK_1807c913c != '\0') & 2);
    uStack_40 = 0xf;
    uStack_48 = 0;
    auStack_58[0] = auStack_58[0] & 0xffffffffffffff00;
    if (param_2[3] < 0x10) {
      if (param_2[2] != 0xffffffffffffffff) {
        memmove(auStack_58,param_2);
      }
    }
    else {
      auStack_58[0] = *param_2;
      *param_2 = 0;
    }
    uStack_48 = param_2[2];
    uStack_40 = param_2[3];
    param_2[3] = 0xf;
    param_2[2] = 0;
    *(undefined1 *)param_2 = 0;
    uVar2 = FUN_18063f0a0(lVar1,auStack_58,*param_3,auStack_38,uVar3,uVar4);
  }
  *param_1 = uVar2;
  return param_1;
}

