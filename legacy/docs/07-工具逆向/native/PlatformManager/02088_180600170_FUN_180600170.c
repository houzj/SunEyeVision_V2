
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180600170(longlong param_1,undefined8 *param_2,int param_3,int param_4,int param_5,
                  undefined8 param_6)

{
  longlong lVar1;
  int iVar2;
  int iVar3;
  int iVar4;
  char cVar5;
  int iVar6;
  int iVar7;
  undefined8 *puVar8;
  undefined8 uVar9;
  longlong lVar10;
  bool bVar11;
  undefined1 auStack_108 [32];
  undefined4 uStack_e8;
  undefined8 *puStack_e0;
  undefined8 *puStack_d8;
  int iStack_c8;
  int iStack_c4;
  int iStack_c0;
  undefined8 uStack_b8;
  longlong lStack_b0;
  undefined8 uStack_a8;
  uint auStack_a0 [2];
  longlong lStack_98;
  undefined8 uStack_90;
  ulonglong uStack_88;
  undefined8 uStack_80;
  undefined8 uStack_78;
  undefined8 *puStack_70;
  longlong lStack_68;
  undefined8 uStack_60;
  undefined8 uStack_58;
  ulonglong uStack_50;
  
  uStack_a8 = 0xfffffffffffffffe;
  uStack_50 = _DAT_1808559e0 ^ (ulonglong)auStack_108;
  uStack_b8 = param_6;
  iStack_c0 = param_4;
  if (param_2[2] != 0) {
    lVar1 = param_1 + 0x58;
    lStack_b0 = lVar1;
    if (lVar1 != 0) {
      EnterCriticalSection(lVar1);
    }
    if ((*(int *)(param_1 + 0x28) == -1) || (*(longlong *)(param_1 + 0x50) == 0)) {
      cVar5 = FUN_18057a5b0(4);
      if (cVar5 != '\0') {
        uVar9 = FUN_18057a310();
        uStack_e8 = 0x5ff;
        FUN_18057a4b0(uVar9,4,&UNK_1807dd918,&UNK_1807dd938);
      }
    }
    else {
      uStack_60 = 0;
      uStack_58 = 0;
      puStack_70 = param_2;
      if (0xf < (ulonglong)param_2[3]) {
        puStack_70 = (undefined8 *)*param_2;
      }
      lStack_68 = param_2[2] + 1;
      iVar6 = HKR_COMM_Write(*(longlong *)(param_1 + 0x50),&puStack_70);
      if (iVar6 == 0) {
        iVar6 = 0;
        lStack_98 = 0;
        uStack_90 = 0;
        uStack_88 = 0;
        uStack_80 = 0;
        uStack_78 = 0;
        bVar11 = *(int *)(param_1 + 0x7f960) != 0;
        if (!bVar11) {
          lStack_98 = param_1 + 0xc0;
          uStack_90 = 0x7d000;
        }
        auStack_a0[0] = (uint)bVar11;
        iVar7 = 0;
        if (0 < param_5) {
          while (*(char *)(param_1 + 0x7f930) == '\0') {
            uStack_80 = CONCAT44(uStack_80._4_4_,100);
            iVar6 = iVar6 + 100;
            iVar7 = HKR_COMM_Read(*(undefined8 *)(param_1 + 0x50),auStack_a0);
            if (iVar7 == 0) {
              if ((*(int *)(param_1 + 0x7f960) == 0) && (0x7cfff < uStack_88)) {
                cVar5 = FUN_18057a5b0(4);
                if (cVar5 != '\0') {
                  uVar9 = FUN_18057a310();
                  uStack_e8 = 0x62e;
                  FUN_18057a4b0(uVar9,4,&UNK_1807d5818,&UNK_1807dd938);
                }
                goto code_r0x000180600551;
              }
              iStack_c8 = 0;
              iStack_c4 = 0;
              lVar10 = param_1 + 0xc0;
              if (*(int *)(param_1 + 0x7f960) != 0) {
                lVar10 = lStack_98;
              }
              if (lVar10 == 0) {
                iVar7 = -0x1fffffff;
              }
              else {
                iVar7 = FUN_180600590(lVar10,uStack_88,&iStack_c8,&iStack_c4);
                iVar4 = iStack_c0;
                iVar3 = iStack_c4;
                iVar2 = iStack_c8;
                if (iVar7 == 0) {
                  if (param_3 != iStack_c4) {
                    cVar5 = FUN_18057a5b0(3);
                    if (cVar5 != '\0') {
                      uVar9 = FUN_18057a310();
                      puStack_d8 = (undefined8 *)CONCAT44(puStack_d8._4_4_,iVar3);
                      puStack_e0 = (undefined8 *)CONCAT44(puStack_e0._4_4_,param_3);
                      uStack_e8 = 0x646;
                      FUN_18057a4b0(uVar9,3,&UNK_1807dd9d0,&UNK_1807dd938);
                    }
                    iVar7 = -0x1ffffef7;
                    goto code_r0x0001806003b6;
                  }
                  if (iStack_c0 == iStack_c8) {
                    lVar10 = param_1 + 0xc0;
                    if (*(int *)(param_1 + 0x7f960) != 0) {
                      lVar10 = lStack_98;
                    }
                    FUN_180577de0(uStack_b8,lVar10,uStack_88);
                  }
                  else {
                    cVar5 = FUN_18057a5b0(4);
                    if (cVar5 != '\0') {
                      uVar9 = FUN_18057a310();
                      puStack_d8 = (undefined8 *)CONCAT44(puStack_d8._4_4_,iVar2);
                      puStack_e0 = (undefined8 *)CONCAT44(puStack_e0._4_4_,iVar4);
                      uStack_e8 = 0x64d;
                      FUN_18057a4b0(uVar9,4,&UNK_1807dd980,&UNK_1807dd938);
                    }
                  }
                  goto code_r0x000180600551;
                }
              }
              cVar5 = FUN_18057a5b0(4);
              if (cVar5 != '\0') {
                uVar9 = FUN_18057a310();
                puStack_e0 = (undefined8 *)CONCAT44(puStack_e0._4_4_,iVar7);
                uStack_e8 = 0x640;
                FUN_18057a4b0(uVar9,4,&UNK_1807dda18,&UNK_1807dd938);
              }
              break;
            }
            iVar7 = -0x1ffffef8;
code_r0x0001806003b6:
            if (param_5 <= iVar6) break;
          }
          if ((iVar7 == -0x1ffffef8) && (cVar5 = FUN_18057a5b0(4), cVar5 != '\0')) {
            if (0xf < (ulonglong)param_2[3]) {
              param_2 = (undefined8 *)*param_2;
            }
            uVar9 = FUN_18057a310();
            puStack_e0 = (undefined8 *)CONCAT44(puStack_e0._4_4_,param_5);
            uStack_e8 = 0x663;
            puStack_d8 = param_2;
            FUN_18057a4b0(uVar9,4,&UNK_1807dd958,&UNK_1807dd938);
          }
        }
      }
      else {
        cVar5 = FUN_18057a5b0(4);
        if (cVar5 != '\0') {
          if (0xf < (ulonglong)param_2[3]) {
            param_2 = (undefined8 *)*param_2;
          }
          puVar8 = (undefined8 *)HKR_COMM_GetLastErrorMsg(*(undefined8 *)(param_1 + 0x50),3);
          uVar9 = FUN_18057a310();
          uStack_e8 = 0x60b;
          puStack_e0 = param_2;
          puStack_d8 = puVar8;
          FUN_18057a4b0(uVar9,4,&UNK_1807dd8f8,&UNK_1807dd938);
        }
      }
    }
code_r0x000180600551:
    if (lVar1 != 0) {
      LeaveCriticalSection(lVar1);
    }
  }
  FUN_180745b60(uStack_50 ^ (ulonglong)auStack_108);
  return;
}

