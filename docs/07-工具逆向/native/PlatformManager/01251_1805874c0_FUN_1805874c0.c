
void FUN_1805874c0(longlong *param_1,ulonglong *param_2,undefined8 param_3,undefined8 param_4)

{
  ulonglong *puVar1;
  longlong lVar2;
  ulonglong uVar3;
  int iVar4;
  ulonglong *puVar5;
  ulonglong uVar6;
  undefined1 auStackX_10 [8];
  undefined *puStackX_18;
  ulonglong uVar7;
  ulonglong uVar8;
  ulonglong uVar9;
  ulonglong uVar10;
  ulonglong uStack_b8;
  undefined *apuStack_a8 [3];
  undefined8 uStack_90;
  undefined8 uStack_88;
  undefined *apuStack_80 [3];
  undefined8 uStack_68;
  undefined4 uStack_58;
  undefined4 uStack_54;
  undefined4 uStack_50;
  undefined4 uStack_4c;
  ulonglong uStack_48;
  
  uStack_68 = 0xfffffffffffffffe;
  uVar7 = *param_2;
  uVar9 = param_2[1];
  lVar2 = param_1[1];
  uStack_90 = *(undefined8 *)(lVar2 + 0x20);
  uStack_88 = *(undefined8 *)(lVar2 + 0x28);
  FUN_180587150((longlong *)(lVar2 + 0x38),&uStack_90);
  puVar5 = *(ulonglong **)(lVar2 + 0x38);
  puVar1 = puVar5 + (ulonglong)*(uint *)(lVar2 + 0x40) * 5;
  uVar8 = uVar7;
  uVar10 = uVar9;
  if (puVar5 != puVar1) {
    do {
      uVar8 = *puVar5;
      uVar3 = puVar5[1];
      uVar6 = uVar9;
      if (uVar3 < uVar9) {
        uVar6 = uVar3;
      }
      uVar10 = uVar3;
      if ((uVar6 == 0) || (iVar4 = func_0x00018074660a(uVar8,uVar7), iVar4 == 0)) {
        if (uVar3 != uVar9) {
          iVar4 = 1;
          if (uVar3 < uVar9) {
            iVar4 = -1;
          }
          if (iVar4 != 0) goto code_r0x000180587572;
        }
        uStack_58 = (undefined4)puVar5[2];
        uStack_54 = *(undefined4 *)((longlong)puVar5 + 0x14);
        uVar8 = puVar5[2];
        uStack_50 = (undefined4)puVar5[3];
        uStack_4c = *(undefined4 *)((longlong)puVar5 + 0x1c);
        uVar10 = puVar5[3];
        uStack_b8 = puVar5[4];
        if ((int)uStack_b8 == 0) goto code_r0x0001805875a2;
        goto code_r0x000180587608;
      }
code_r0x000180587572:
      puVar5 = puVar5 + 5;
    } while (puVar5 != puVar1);
  }
  uVar8 = uVar8 & 0xffffffff00000000;
  uStack_b8 = uStack_b8 & 0xffffffff00000000;
code_r0x0001805875a2:
  puStackX_18 = &UNK_1807ca1f0;
  __0exception_std__QEAA_AEBQEBD_Z(apuStack_a8,&puStackX_18);
  apuStack_a8[0] = &UNK_1807c9090;
  __0exception_std__QEAA_AEBV01__Z(apuStack_80,apuStack_a8);
  apuStack_80[0] = &UNK_1807c9090;
  func_0x0001807464e2(apuStack_80,&UNK_18084e0d0);
  __1exception_std__UEAA_XZ(apuStack_a8);
  uStack_58 = (undefined4)uVar8;
  uStack_54 = (undefined4)(uVar8 >> 0x20);
  uStack_50 = (undefined4)uVar10;
  uStack_4c = (undefined4)(uVar10 >> 0x20);
code_r0x000180587608:
  uStack_48 = uStack_b8;
  FUN_180588270(*param_1 + 0xc,&uStack_58,auStackX_10,param_4,uVar8,uVar10);
  return;
}

