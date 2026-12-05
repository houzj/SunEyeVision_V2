
/* WARNING: Removing unreachable block (ram,0x0001806a7fd3) */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806a7f50(longlong *param_1)

{
  ulonglong uVar1;
  code *pcVar2;
  short sVar3;
  int iVar4;
  longlong lVar5;
  undefined8 ******ppppppuVar6;
  longlong lVar7;
  undefined1 auStack_88 [32];
  longlong *plStack_68;
  longlong alStack_58 [2];
  undefined8 *****pppppuStack_48;
  undefined1 uStack_40;
  ulonglong uStack_38;
  ulonglong uStack_30;
  ulonglong uStack_28;
  
  alStack_58[1] = 0xfffffffffffffffe;
  uStack_28 = _DAT_1808559e0 ^ (ulonglong)auStack_88;
  if (((param_1[0xf] != 0) && (*(char *)((longlong)param_1 + 0x82) != '\0')) &&
     (sVar3 = (**(code **)(*param_1 + 0x18))(param_1,0xffff), sVar3 != -1)) {
    uStack_30 = 0xf;
    pppppuStack_48 = (undefined8 ******)0x0;
    uStack_38 = 8;
    uStack_40 = 0;
code_r0x0001806a7fe1:
    do {
      ppppppuVar6 = &pppppuStack_48;
      if (0xf < uStack_30) {
        ppppppuVar6 = (undefined8 ******)pppppuStack_48;
      }
      plStack_68 = alStack_58;
      iVar4 = _unshift___codecvt__WDH_std__QEBAHAEAHPEAD1AEAPEAD_Z
                        (param_1[0xf],(longlong)param_1 + 0x84,ppppppuVar6,
                         (undefined1 *)(uStack_38 + (longlong)ppppppuVar6));
      if (iVar4 == 0) {
        *(undefined1 *)((longlong)param_1 + 0x82) = 0;
      }
      else if (iVar4 != 1) goto code_r0x0001806a8147;
      ppppppuVar6 = &pppppuStack_48;
      if (0xf < uStack_30) {
        ppppppuVar6 = (undefined8 ******)pppppuStack_48;
      }
      lVar7 = alStack_58[0] - (longlong)ppppppuVar6;
      if (lVar7 != 0) {
        ppppppuVar6 = &pppppuStack_48;
        if (0xf < uStack_30) {
          ppppppuVar6 = (undefined8 ******)pppppuStack_48;
        }
        lVar5 = fwrite(ppppppuVar6,1,lVar7,param_1[0x12]);
        if (lVar7 != lVar5) goto code_r0x0001806a8147;
      }
      if (*(char *)((longlong)param_1 + 0x82) == '\0') goto code_r0x0001806a8147;
      if (lVar7 == 0) {
        if (-uStack_38 - 1 < 9) {
          __Xlength_error_std__YAXPEBD_Z(&UNK_1807c5848);
          pcVar2 = (code *)swi(3);
          (*pcVar2)();
          return;
        }
        uVar1 = uStack_38 + 8;
        if (uVar1 == 0xffffffffffffffff) {
          __Xlength_error_std__YAXPEBD_Z(&UNK_1807c5848);
          pcVar2 = (code *)swi(3);
          (*pcVar2)();
          return;
        }
        if (uStack_30 < uVar1) {
          FUN_180578230(&pppppuStack_48,uVar1);
          if (uVar1 == 0) goto code_r0x0001806a7fe1;
        }
        else if (uVar1 == 0) {
          uStack_38 = 0;
          ppppppuVar6 = &pppppuStack_48;
          if (0xf < uStack_30) {
            ppppppuVar6 = (undefined8 ******)pppppuStack_48;
          }
          *(undefined1 *)ppppppuVar6 = 0;
          goto code_r0x0001806a7fe1;
        }
        ppppppuVar6 = &pppppuStack_48;
        if (0xf < uStack_30) {
          ppppppuVar6 = (undefined8 ******)pppppuStack_48;
        }
        *(undefined8 *)(uStack_38 + (longlong)ppppppuVar6) = 0;
        ppppppuVar6 = &pppppuStack_48;
        if (0xf < uStack_30) {
          ppppppuVar6 = (undefined8 ******)pppppuStack_48;
        }
        uStack_38 = uVar1;
        *(undefined1 *)(uVar1 + (longlong)ppppppuVar6) = 0;
      }
    } while( true );
  }
code_r0x0001806a815e:
  FUN_180745b60(uStack_28 ^ (ulonglong)auStack_88);
  return;
code_r0x0001806a8147:
  if (0xf < uStack_30) {
    __3_YAXPEAX_Z(pppppuStack_48);
  }
  goto code_r0x0001806a815e;
}

