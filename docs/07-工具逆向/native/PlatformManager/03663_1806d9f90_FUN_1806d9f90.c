
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806d9f90(int param_1,longlong *param_2,undefined8 param_3)

{
  code *pcVar1;
  int iVar2;
  longlong *plVar3;
  undefined1 *puVar4;
  undefined8 uVar5;
  ulonglong *puVar6;
  undefined1 *puVar7;
  int iVar8;
  ulonglong uVar9;
  undefined1 *puVar10;
  int iVar11;
  uint uVar12;
  undefined1 *puVar13;
  ulonglong uVar14;
  bool bVar15;
  undefined1 auStack_148 [32];
  undefined1 *puStack_128;
  uint uStack_118;
  undefined8 uStack_110;
  int iStack_108;
  undefined1 *puStack_100;
  longlong lStack_f8;
  undefined8 uStack_f0;
  longlong *plStack_e8;
  undefined8 uStack_e0;
  undefined1 uStack_d8;
  undefined7 uStack_d7;
  undefined1 *puStack_c8;
  undefined1 *puStack_c0;
  undefined1 uStack_b8;
  undefined7 uStack_b7;
  ulonglong uStack_a8;
  ulonglong uStack_a0;
  ulonglong auStack_98 [2];
  ulonglong uStack_88;
  ulonglong uStack_80;
  int iStack_78;
  undefined4 uStack_74;
  ulonglong uStack_60;
  ulonglong uStack_48;
  
  uStack_e0 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_148;
  uStack_110 = param_3;
  iStack_108 = param_1;
  FUN_18058fdd0(param_3);
  plVar3 = (longlong *)(**(code **)(*param_2 + 0xa8))(param_2);
  puStack_100 = (undefined1 *)0x0;
  lStack_f8 = 0;
  uStack_f0 = 0;
  plStack_e8 = plVar3;
  (**(code **)(*plVar3 + 0x78))(plVar3,param_2,&puStack_100);
  uVar9 = 0;
  uStack_118 = 0;
  puVar7 = puStack_100;
  uVar14 = uVar9;
  if (lStack_f8 - (longlong)puStack_100 >> 3 != 0) {
    do {
      iVar2 = 1;
      bVar15 = *(int *)(*(longlong *)(puVar7 + uVar14) + 0x40) == 3;
      uVar12 = (uint)uVar9;
      if (bVar15) {
        iVar2 = (**(code **)(*plVar3 + 0x28))(plVar3,param_2,*(longlong *)(puVar7 + uVar14));
        puVar7 = puStack_100;
        uVar12 = uStack_118;
      }
      iVar8 = 0;
      if (0 < iVar2) {
        do {
          puStack_c0 = (undefined1 *)0xf;
          puStack_c8 = (undefined1 *)0x0;
          uStack_d8 = 0;
          if (*(int *)(&UNK_180762cf0 +
                      (longlong)*(int *)(*(longlong *)(puVar7 + uVar14) + 0x3c) * 4) == 10) {
            uStack_a0 = 0xf;
            uStack_a8 = 0;
            uStack_b8 = 0;
            FUN_18071fa40(&iStack_78);
            iStack_78 = param_1 + 1;
            iVar11 = -1;
            if (bVar15) {
              iVar11 = iVar8;
            }
            puStack_128 = &uStack_b8;
            FUN_180725550(&iStack_78,param_2,*(undefined8 *)(puStack_100 + uVar14),iVar11);
            FUN_180581e20(&uStack_d8,&UNK_1807657f8,2);
            uVar9 = 0xffffffffffffffff;
            if (uStack_a8 != 0xffffffffffffffff) {
              uVar9 = uStack_a8;
            }
            if (-(longlong)puStack_c8 - 1U <= uVar9) {
              puVar7 = puStack_c8;
              __Xlength_error_std__YAXPEBD_Z(&UNK_1807c5848);
              goto code_r0x0001806da46d;
            }
            if (uVar9 != 0) {
              puVar7 = puStack_c8 + uVar9;
              if (puVar7 == (undefined1 *)0xffffffffffffffff) {
                __Xlength_error_std__YAXPEBD_Z(&UNK_1807c5848);
                pcVar1 = (code *)swi(3);
                (*pcVar1)();
                return;
              }
              if (puStack_c0 < puVar7) {
                FUN_180578230(&uStack_d8,puVar7,puStack_c8);
code_r0x0001806da183:
                param_3 = uStack_110;
                if (puVar7 == (undefined1 *)0x0) goto code_r0x0001806da1e9;
              }
              else if (puVar7 == (undefined1 *)0x0) {
                puVar4 = &uStack_d8;
                if ((undefined1 *)0xf < puStack_c0) {
                  puVar4 = (undefined1 *)CONCAT71(uStack_d7,uStack_d8);
                }
                puStack_c8 = puVar7;
                *puVar4 = 0;
                goto code_r0x0001806da183;
              }
              puVar4 = &uStack_b8;
              if (0xf < uStack_a0) {
                puVar4 = (undefined1 *)CONCAT71(uStack_b7,uStack_b8);
              }
              puVar10 = (undefined1 *)CONCAT71(uStack_d7,uStack_d8);
              puVar13 = &uStack_d8;
              if ((undefined1 *)0xf < puStack_c0) {
                puVar13 = puVar10;
              }
              if (uVar9 != 0) {
                func_0x000180746604(puVar13 + (longlong)puStack_c8,puVar4,uVar9);
                puVar10 = (undefined1 *)CONCAT71(uStack_d7,uStack_d8);
              }
              puVar4 = &uStack_d8;
              if ((undefined1 *)0xf < puStack_c0) {
                puVar4 = puVar10;
              }
              puStack_c8 = puVar7;
              puVar4[(longlong)puVar7] = 0;
              param_3 = uStack_110;
            }
code_r0x0001806da1e9:
            param_1 = iStack_108;
            FUN_180581f70(&uStack_d8,(longlong)(iStack_108 * 2),0x20);
            FUN_180581e20(&uStack_d8,&UNK_1807657fc,1);
            FUN_18071fbb0(&iStack_78);
            if (0xf < uStack_a0) {
              func_0x000180745cac(CONCAT71(uStack_b7,uStack_b8));
            }
          }
          else {
            iVar11 = -1;
            if (bVar15) {
              iVar11 = iVar8;
            }
            FUN_1807256c0(param_2,*(longlong *)(puVar7 + uVar14),iVar11,&uStack_d8);
          }
          uStack_80 = 0xf;
          uStack_88 = 0;
          auStack_98[0] = auStack_98[0] & 0xffffffffffffff00;
          plVar3 = *(longlong **)(puStack_100 + uVar14);
          if (*(char *)((longlong)plVar3 + 0x44) == '\0') {
            if (auStack_98 != (ulonglong *)*plVar3) {
              FUN_180577f30(auStack_98,(ulonglong *)*plVar3,0);
            }
          }
          else {
            uVar5 = FUN_1805fb7b0(&iStack_78,&UNK_180765804,plVar3[1]);
            puVar6 = (ulonglong *)FUN_180583260(&uStack_b8,uVar5,&UNK_180765800);
            if (auStack_98 != puVar6) {
              if (0xf < uStack_80) {
                func_0x000180745cac();
              }
              uStack_80 = 0xf;
              uStack_88 = 0;
              auStack_98[0] = auStack_98[0] & 0xffffffffffffff00;
              if (puVar6[3] < 0x10) {
                if (puVar6[2] != 0xffffffffffffffff) {
                  memmove(auStack_98,puVar6);
                }
              }
              else {
                auStack_98[0] = *puVar6;
                *puVar6 = 0;
              }
              uStack_88 = puVar6[2];
              uStack_80 = puVar6[3];
              puVar6[3] = 0xf;
              puVar6[2] = 0;
              *(undefined1 *)puVar6 = 0;
            }
            if (0xf < uStack_a0) {
              func_0x000180745cac(CONCAT71(uStack_b7,uStack_b8));
            }
            uStack_a0 = 0xf;
            uStack_a8 = 0;
            uStack_b8 = 0;
            param_3 = uStack_110;
            if (0xf < uStack_60) {
              func_0x000180745cac(CONCAT44(uStack_74,iStack_78));
              param_3 = uStack_110;
            }
          }
          uVar5 = FUN_180583670(&iStack_78,auStack_98,&UNK_1807cb50c);
          uVar5 = FUN_1806c0350(&uStack_b8,uVar5);
          FUN_180638fa0(param_3,uVar5);
          if (0xf < uStack_a0) {
            func_0x000180745cac(CONCAT71(uStack_b7,uStack_b8));
          }
          uStack_a0 = 0xf;
          uStack_a8 = 0;
          uStack_b8 = 0;
          if (0xf < uStack_60) {
            func_0x000180745cac(CONCAT44(uStack_74,iStack_78));
          }
          if (0xf < uStack_80) {
            func_0x000180745cac(auStack_98[0]);
          }
          uStack_80 = 0xf;
          uStack_88 = 0;
          auStack_98[0] = auStack_98[0] & 0xffffffffffffff00;
          if ((undefined1 *)0xf < puStack_c0) {
            func_0x000180745cac(CONCAT71(uStack_d7,uStack_d8));
          }
          iVar8 = iVar8 + 1;
          puVar7 = puStack_100;
          uVar12 = uStack_118;
        } while (iVar8 < iVar2);
      }
      uStack_118 = uVar12 + 1;
      uVar9 = (ulonglong)uStack_118;
      uVar14 = uVar14 + 8;
      plVar3 = plStack_e8;
    } while ((ulonglong)(longlong)(int)uStack_118 < (ulonglong)(lStack_f8 - (longlong)puVar7 >> 3));
  }
code_r0x0001806da46d:
  if (puVar7 != (undefined1 *)0x0) {
    func_0x000180745cac(puVar7);
  }
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_148);
  return;
}

