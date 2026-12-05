
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806d4c60(undefined8 *param_1,longlong *param_2,longlong *param_3,longlong param_4,
                  undefined8 param_5,undefined8 *param_6)

{
  ulonglong *puVar1;
  longlong lVar2;
  char cVar3;
  int iVar4;
  undefined8 uVar5;
  longlong *plVar6;
  longlong lVar7;
  int iVar8;
  undefined1 auStack_f8 [32];
  undefined8 uStack_d8;
  longlong *plStack_d0;
  undefined1 auStack_c8 [4];
  int iStack_c4;
  longlong lStack_c0;
  undefined8 *puStack_b8;
  undefined8 uStack_b0;
  longlong lStack_a8;
  undefined8 *puStack_a0;
  undefined8 uStack_98;
  undefined1 uStack_90;
  undefined7 uStack_8f;
  undefined8 uStack_80;
  ulonglong uStack_78;
  undefined8 auStack_70 [3];
  ulonglong uStack_58;
  ulonglong uStack_38;
  
  uStack_98 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_f8;
  uStack_b0 = param_5;
  puStack_b8 = param_6;
  iStack_c4 = 0;
  lStack_a8 = param_4;
  puStack_a0 = param_1;
  if (param_2 == param_3) {
    iVar8 = 0;
    iVar4 = func_0x0001806e3770(param_6);
    if (0 < iVar4) {
      plVar6 = (longlong *)*puStack_b8;
      iStack_c4 = *(int *)(lStack_a8 + 0x38);
      lVar7 = 0;
      do {
        if (*(int *)(lVar7 + *plVar6) == iStack_c4) {
          uVar5 = FUN_1805fb7b0(auStack_70,&UNK_180767208,uStack_b0);
          uStack_d8 = FUN_180583260(&uStack_90,uVar5,&UNK_180767390);
          FUN_1806c8710(*puStack_a0,puStack_a0[1] + 0x20,puStack_a0[2],7);
          if (0xf < uStack_78) {
            func_0x000180745cac(CONCAT71(uStack_8f,uStack_90));
          }
          uStack_78 = 0xf;
          uStack_80 = 0;
          uStack_90 = 0;
          if (0xf < uStack_58) {
            func_0x000180745cac(auStack_70[0]);
          }
          break;
        }
        iVar8 = iVar8 + 1;
        lVar7 = lVar7 + 0x10;
        iVar4 = func_0x0001806e3770(puStack_b8);
      } while (iVar8 < iVar4);
    }
  }
  else {
    iStack_c4 = 0;
    iVar4 = func_0x0001806e3770(param_6);
    if (0 < iVar4) {
      lVar7 = 0;
      do {
        if (*(int *)(lVar7 + *(longlong *)*puStack_b8) == *(int *)(*param_2 + 0x38)) {
          lVar2 = lVar7 + *(longlong *)*puStack_b8;
          iVar4 = *(int *)(*param_2 + 0x3c);
          if (iVar4 == 10) {
            if (*(int *)(lVar2 + 4) == 4) {
              plStack_d0 = *(longlong **)(lVar2 + 8);
              uStack_d8 = uStack_b0;
              cVar3 = FUN_1806d4c60(puStack_a0,param_2 + 1,param_3,lStack_a8);
              if (cVar3 == '\0') break;
            }
          }
          else {
            if (iVar4 != 0xb) {
              auStack_c8[0] = 0;
              uVar5 = func_0x0001806e5510(auStack_70,3,&UNK_1807655f8,0x16e7);
              uVar5 = FUN_1806e5700(uVar5,&UNK_180767348);
              uVar5 = FUN_1806e5670(uVar5,iVar4);
              func_0x0001806e5630(auStack_c8,uVar5);
              FUN_1806e55d0(auStack_70);
              break;
            }
            if (*(int *)(lVar2 + 4) == 3) {
              lStack_c0 = 0;
              plVar6 = *(longlong **)(lVar2 + 8);
              puVar1 = (ulonglong *)(plVar6 + 2);
              if (0xf < (ulonglong)plVar6[3]) {
                plVar6 = (longlong *)*plVar6;
              }
              cVar3 = FUN_1806f6fb0(&lStack_c0,plVar6,*puVar1 & 0xffffffff);
              if (cVar3 != '\0') {
                plStack_d0 = &lStack_c0;
                uStack_d8 = uStack_b0;
                cVar3 = FUN_1806d4c60(puStack_a0,param_2 + 1,param_3,lStack_a8);
                if (cVar3 == '\0') {
                  if (lStack_c0 != 0) {
                    FUN_1806f69a0(&lStack_c0);
                  }
                  break;
                }
              }
              if (lStack_c0 != 0) {
                FUN_1806f69a0(&lStack_c0);
              }
            }
          }
        }
        iStack_c4 = iStack_c4 + 1;
        lVar7 = lVar7 + 0x10;
        iVar4 = func_0x0001806e3770(puStack_b8);
      } while (iStack_c4 < iVar4);
    }
  }
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_f8);
  return;
}

