
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806a75a0(longlong param_1)

{
  ulonglong uVar1;
  code *pcVar2;
  int iVar3;
  undefined1 *puVar4;
  longlong lVar5;
  undefined1 *puVar6;
  undefined1 auStack_a8 [32];
  longlong *plStack_88;
  undefined1 *puStack_80;
  undefined1 *puStack_78;
  undefined1 **ppuStack_70;
  undefined1 auStack_68 [2];
  undefined1 auStack_66 [6];
  longlong lStack_60;
  undefined1 *puStack_58;
  undefined8 uStack_50;
  undefined1 uStack_48;
  undefined7 uStack_47;
  ulonglong uStack_38;
  ulonglong uStack_30;
  ulonglong uStack_28;
  
  uStack_50 = 0xfffffffffffffffe;
  uStack_28 = _DAT_1808559e0 ^ (ulonglong)auStack_a8;
  uVar1 = **(ulonglong **)(param_1 + 0x38);
  if (uVar1 != 0) {
    iVar3 = **(int **)(param_1 + 0x50);
    if (uVar1 < uVar1 + (longlong)iVar3 * 2) {
      **(int **)(param_1 + 0x50) = iVar3 + -1;
      **(longlong **)(param_1 + 0x38) = **(longlong **)(param_1 + 0x38) + 2;
      goto code_r0x0001806a7866;
    }
  }
  if (*(longlong *)(param_1 + 0x90) != 0) {
    if (**(longlong **)(param_1 + 0x18) == param_1 + 0x80) {
      _setg___basic_streambuf__WU__char_traits__W_std___std__IEAAXPEA_W00_Z
                (param_1,*(undefined8 *)(param_1 + 0x68),*(undefined8 *)(param_1 + 0x68),
                 *(undefined8 *)(param_1 + 0x70));
    }
    if (*(longlong *)(param_1 + 0x78) == 0) {
      fgetwc(*(undefined8 *)(param_1 + 0x90));
    }
    else {
      uStack_30 = 0xf;
      uStack_38 = 0;
      uStack_48 = 0;
code_r0x0001806a7687:
      do {
        iVar3 = fgetc();
        if (iVar3 == -1) goto code_r0x0001806a7852;
        if (-uStack_38 - 1 < 2) {
          __Xlength_error_std__YAXPEBD_Z(&UNK_1807c5848);
          pcVar2 = (code *)swi(3);
          (*pcVar2)();
          return;
        }
        uVar1 = uStack_38 + 1;
        if (uVar1 == 0xffffffffffffffff) {
          __Xlength_error_std__YAXPEBD_Z(&UNK_1807c5848);
          pcVar2 = (code *)swi(3);
          (*pcVar2)();
          return;
        }
        if (uStack_30 < uVar1) {
          FUN_180578230(&uStack_48,uVar1,uStack_38);
code_r0x0001806a76f4:
          if (uVar1 != 0) goto code_r0x0001806a7701;
        }
        else {
          if (uVar1 == 0) {
            uStack_38 = 0;
            puVar4 = &uStack_48;
            if (0xf < uStack_30) {
              puVar4 = (undefined1 *)CONCAT71(uStack_47,uStack_48);
            }
            *puVar4 = 0;
            goto code_r0x0001806a76f4;
          }
code_r0x0001806a7701:
          puVar4 = &uStack_48;
          if (0xf < uStack_30) {
            puVar4 = (undefined1 *)CONCAT71(uStack_47,uStack_48);
          }
          puVar4[uStack_38] = (char)iVar3;
          puVar4 = &uStack_48;
          if (0xf < uStack_30) {
            puVar4 = (undefined1 *)CONCAT71(uStack_47,uStack_48);
          }
          uStack_38 = uVar1;
          puVar4[uVar1] = 0;
        }
        puVar4 = &uStack_48;
        if (0xf < uStack_30) {
          puVar4 = (undefined1 *)CONCAT71(uStack_47,uStack_48);
        }
        puVar6 = &uStack_48;
        if (0xf < uStack_30) {
          puVar6 = (undefined1 *)CONCAT71(uStack_47,uStack_48);
        }
        ppuStack_70 = &puStack_58;
        puStack_78 = auStack_66;
        puStack_80 = auStack_68;
        plStack_88 = &lStack_60;
        iVar3 = _in___codecvt__WDH_std__QEBAHAEAHPEBD1AEAPEBDPEA_W3AEAPEA_W_Z
                          (*(undefined8 *)(param_1 + 0x78),param_1 + 0x84,puVar6,puVar4 + uStack_38)
        ;
        if (iVar3 < 0) goto code_r0x0001806a7852;
        if (iVar3 < 2) {
          if (puStack_58 != auStack_68) {
            puVar4 = &uStack_48;
            if (0xf < uStack_30) {
              puVar4 = (undefined1 *)CONCAT71(uStack_47,uStack_48);
            }
            iVar3 = ((int)uStack_38 - (int)lStack_60) + (int)puVar4;
            lVar5 = (longlong)iVar3;
            if (0 < iVar3) {
              do {
                lVar5 = lVar5 + -1;
                ungetc((int)*(char *)(lVar5 + lStack_60),*(undefined8 *)(param_1 + 0x90));
              } while (0 < lVar5);
            }
            goto code_r0x0001806a7852;
          }
          puVar4 = &uStack_48;
          if (0xf < uStack_30) {
            puVar4 = (undefined1 *)CONCAT71(uStack_47,uStack_48);
          }
          FUN_180578160(&uStack_48,0,lStack_60 - (longlong)puVar4);
          goto code_r0x0001806a7687;
        }
        if (iVar3 != 3) goto code_r0x0001806a7852;
      } while (uStack_38 < 2);
      puVar4 = &uStack_48;
      if (0xf < uStack_30) {
        puVar4 = (undefined1 *)CONCAT71(uStack_47,uStack_48);
      }
      memcpy_s(auStack_68,2,puVar4,2);
code_r0x0001806a7852:
      if (0xf < uStack_30) {
        __3_YAXPEAX_Z(CONCAT71(uStack_47,uStack_48));
      }
    }
  }
code_r0x0001806a7866:
  FUN_180745b60(uStack_28 ^ (ulonglong)auStack_a8);
  return;
}

