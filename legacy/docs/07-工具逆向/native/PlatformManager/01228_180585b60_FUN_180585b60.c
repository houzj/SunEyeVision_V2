
void FUN_180585b60(longlong param_1,ulonglong *param_2,undefined8 param_3,undefined8 param_4)

{
  ulonglong *puVar1;
  ulonglong uVar2;
  ulonglong uVar3;
  int iVar4;
  ulonglong *puVar5;
  ulonglong uVar6;
  undefined *puStackX_10;
  undefined8 uStack_98;
  undefined8 uStack_90;
  ulonglong uStack_88;
  undefined8 uStack_78;
  undefined8 uStack_70;
  undefined *apuStack_68 [3];
  undefined *apuStack_50 [3];
  
  uVar2 = *param_2;
  uVar3 = param_2[1];
  uStack_78 = *(undefined8 *)(param_1 + 0x20);
  uStack_70 = *(undefined8 *)(param_1 + 0x28);
  FUN_180587150(param_1 + 0x38,&uStack_78,param_3,param_4,0xfffffffffffffffe);
  puVar5 = *(ulonglong **)(param_1 + 0x38);
  puVar1 = puVar5 + (ulonglong)*(uint *)(param_1 + 0x40) * 5;
  uStack_98 = uVar2;
  uStack_90 = uVar3;
  if (puVar5 != puVar1) {
    do {
      uStack_98 = *puVar5;
      uStack_90 = puVar5[1];
      uVar6 = uVar3;
      if (uStack_90 < uVar3) {
        uVar6 = uStack_90;
      }
      if ((uVar6 == 0) || (iVar4 = func_0x00018074660a(uStack_98,uVar2), iVar4 == 0)) {
        if (uStack_90 != uVar3) {
          iVar4 = 1;
          if (uStack_90 < uVar3) {
            iVar4 = -1;
          }
          if (iVar4 != 0) goto code_r0x000180585c12;
        }
        uStack_98._0_4_ = (undefined4)puVar5[2];
        uStack_98._4_4_ = *(undefined4 *)((longlong)puVar5 + 0x14);
        uStack_90._0_4_ = (undefined4)puVar5[3];
        uStack_90._4_4_ = *(undefined4 *)((longlong)puVar5 + 0x1c);
        uStack_88 = puVar5[4];
        uVar2 = puVar5[2];
        uVar3 = puVar5[3];
        if ((int)uStack_88 == 0) goto code_r0x000180585c42;
        goto code_r0x000180585ca8;
      }
code_r0x000180585c12:
      puVar5 = puVar5 + 5;
    } while (puVar5 != puVar1);
  }
  uStack_98 = uStack_98 & 0xffffffff00000000;
  uStack_88 = uStack_88 & 0xffffffff00000000;
  uVar2 = uStack_98;
  uVar3 = uStack_90;
code_r0x000180585c42:
  uStack_90 = uVar3;
  uStack_98 = uVar2;
  puStackX_10 = &UNK_1807ca1f0;
  __0exception_std__QEAA_AEBQEBD_Z(apuStack_68,&puStackX_10);
  apuStack_68[0] = &UNK_1807c9090;
  __0exception_std__QEAA_AEBV01__Z(apuStack_50,apuStack_68);
  apuStack_50[0] = &UNK_1807c9090;
  func_0x0001807464e2(apuStack_50,&UNK_18084e0d0);
  __1exception_std__UEAA_XZ(apuStack_68);
code_r0x000180585ca8:
  *(undefined4 *)(param_1 + 0x48) = (undefined4)uStack_98;
  *(undefined4 *)(param_1 + 0x4c) = uStack_98._4_4_;
  *(undefined4 *)(param_1 + 0x50) = (undefined4)uStack_90;
  *(undefined4 *)(param_1 + 0x54) = uStack_90._4_4_;
  *(ulonglong *)(param_1 + 0x58) = uStack_88;
  return;
}

