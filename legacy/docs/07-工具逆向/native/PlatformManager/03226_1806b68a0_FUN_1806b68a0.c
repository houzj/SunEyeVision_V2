
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806b68a0(longlong *param_1,undefined1 *param_2)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  char cVar5;
  int iVar6;
  longlong *plVar7;
  undefined8 uVar8;
  longlong *plVar9;
  undefined *puVar10;
  undefined1 *puVar11;
  undefined4 extraout_XMM0_Da;
  undefined1 auStack_98 [32];
  undefined8 uStack_78;
  longlong *plStack_70;
  longlong *plStack_68;
  undefined8 uStack_60;
  undefined1 uStack_58;
  undefined7 uStack_57;
  undefined8 uStack_48;
  ulonglong uStack_40;
  ulonglong uStack_38;
  
  uStack_60 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_98;
  plStack_68 = param_1;
  if (param_1 != (longlong *)0x0) {
    *(undefined1 *)(param_1 + 9) = 1;
    EnterCriticalSection(param_1 + 4);
  }
  if (param_1[3] == 0) {
    *param_2 = 0;
    (**(code **)(*param_1 + 0x28))(param_1);
  }
  else {
    *param_2 = 1;
    plVar7 = (longlong *)FUN_180746068(0x30,0x180878bb9);
    plVar9 = (longlong *)0x0;
    if (plVar7 != (longlong *)0x0) {
      *plVar7 = (longlong)&UNK_1807c5fa0;
      plVar7[1] = 0;
      plVar7[3] = 0;
      plVar7[4] = 0;
      plVar7[5] = 0;
      plVar7[2] = 0;
      plVar9 = plVar7;
    }
    if (plVar9 == (longlong *)0x0) {
      cVar5 = FUN_18057a5b0(4);
      if (cVar5 != '\0') {
        uVar8 = FUN_18057a310();
        uStack_78 = CONCAT44(uStack_78._4_4_,0x1ab);
        FUN_18057a4b0(uVar8,4,&UNK_1807ed8e0,&UNK_1807ed900);
      }
    }
    else {
      plVar7 = (longlong *)(**(code **)(*param_1 + 0x28))(param_1);
      if (plVar7 == (longlong *)0x0) {
        cVar5 = FUN_18057a5b0(4);
        if (cVar5 != '\0') {
          uVar8 = FUN_18057a310();
          uStack_78 = CONCAT44(uStack_78._4_4_,0x1b4);
          FUN_18057a4b0(uVar8,4,&UNK_1807ed8c0,&UNK_1807ed900);
        }
code_r0x0001806b6bb9:
        (**(code **)*plVar9)(plVar9,1);
      }
      else {
        if (plVar7 != plVar9) {
          (**(code **)(*plVar9 + 0x30))(plVar9);
          FUN_180573210(plVar9,plVar7);
        }
        puVar1 = (undefined8 *)param_1[2];
        puVar2 = (undefined8 *)*puVar1;
        while (puVar2 != puVar1) {
          plVar7 = puVar2 + 4;
          uStack_40 = 0xf;
          uStack_48 = 0;
          uStack_58 = 0;
          FUN_180577de0(&uStack_58,&UNK_1807c90ad,0);
          iVar6 = FUN_1806aaa50(puVar2[8],&uStack_58);
          if (iVar6 != 0) {
            cVar5 = FUN_18057a5b0(4);
            if (cVar5 != '\0') {
              if (0xf < (ulonglong)puVar2[7]) {
                plVar7 = (longlong *)*plVar7;
              }
              if ((uRam00000001808793b0 & 1) == 0) {
                uRam00000001808793b0 = uRam00000001808793b0 | 1;
                uRam0000000180879360 = 1;
                uRam0000000180879368 = 0;
                uRam0000000180879370 = 0;
                uRam0000000180879378 = 0;
                uRam0000000180879380 = 0;
                uRam0000000180879388 = 0;
                uRam0000000180879390 = 0;
                uRam0000000180879398 = 0;
                uRam00000001808793a0 = 0;
                FUN_180745c88(&UNK_18075e4e0);
              }
              uStack_78 = CONCAT44(uStack_78._4_4_,0x1c0);
              puVar10 = &UNK_1807ed890;
              uVar8 = 0x180879360;
              plStack_70 = plVar7;
code_r0x0001806b6b94:
              FUN_18057a4b0(uVar8,4,puVar10,&UNK_1807ed900);
            }
code_r0x0001806b6ba6:
            if (0xf < uStack_40) {
              __3_YAXPEAX_Z(CONCAT71(uStack_57,uStack_58));
            }
            goto code_r0x0001806b6bb9;
          }
          puVar11 = &uStack_58;
          if (0xf < uStack_40) {
            puVar11 = (undefined1 *)CONCAT71(uStack_57,uStack_58);
          }
          uStack_78 = uStack_48;
          iVar6 = FUN_1806b5380(extraout_XMM0_Da,plVar9,plVar7,puVar11);
          if (iVar6 != 0) {
            cVar5 = FUN_18057a5b0(4);
            if (cVar5 != '\0') {
              if (0xf < (ulonglong)puVar2[7]) {
                plVar7 = (longlong *)*plVar7;
              }
              uVar8 = FUN_18057a310();
              uStack_78 = CONCAT44(uStack_78._4_4_,0x1c6);
              puVar10 = &UNK_1807edaa8;
              plStack_70 = plVar7;
              goto code_r0x0001806b6b94;
            }
            goto code_r0x0001806b6ba6;
          }
          if (0xf < uStack_40) {
            __3_YAXPEAX_Z(CONCAT71(uStack_57,uStack_58));
          }
          if (*(char *)((longlong)puVar2 + 0x19) == '\0') {
            puVar3 = (undefined8 *)puVar2[2];
            if (*(char *)((longlong)puVar3 + 0x19) == '\0') {
              cVar5 = *(char *)((longlong)*puVar3 + 0x19);
              puVar2 = puVar3;
              puVar3 = (undefined8 *)*puVar3;
              while (cVar5 == '\0') {
                cVar5 = *(char *)((longlong)*puVar3 + 0x19);
                puVar2 = puVar3;
                puVar3 = (undefined8 *)*puVar3;
              }
            }
            else {
              cVar5 = *(char *)((longlong)puVar2[1] + 0x19);
              puVar4 = (undefined8 *)puVar2[1];
              puVar3 = puVar2;
              while ((puVar2 = puVar4, cVar5 == '\0' && (puVar3 == (undefined8 *)puVar2[2]))) {
                cVar5 = *(char *)((longlong)puVar2[1] + 0x19);
                puVar4 = (undefined8 *)puVar2[1];
                puVar3 = puVar2;
              }
            }
          }
        }
      }
    }
  }
  LeaveCriticalSection(param_1 + 4);
  *(undefined1 *)(param_1 + 9) = 0;
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_98);
  return;
}

