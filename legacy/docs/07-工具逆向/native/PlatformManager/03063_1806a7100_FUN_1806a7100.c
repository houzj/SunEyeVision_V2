
/* WARNING: Removing unreachable block (ram,0x0001806a7216) */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806a7100(longlong param_1,short param_2)

{
  ulonglong uVar1;
  short *psVar2;
  code *pcVar3;
  int iVar4;
  longlong lVar5;
  undefined8 ****ppppuVar6;
  longlong lVar7;
  undefined1 auStack_b8 [32];
  short **ppsStack_98;
  undefined8 ***pppuStack_90;
  undefined1 *puStack_88;
  longlong *plStack_80;
  short sStack_78;
  undefined1 auStack_76 [6];
  short *psStack_70;
  longlong alStack_68 [2];
  undefined8 ***pppuStack_58;
  undefined1 uStack_50;
  ulonglong uStack_48;
  ulonglong uStack_40;
  ulonglong uStack_38;
  
  alStack_68[1] = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_b8;
  if (param_2 != -1) {
    uVar1 = **(ulonglong **)(param_1 + 0x40);
    if (uVar1 != 0) {
      iVar4 = **(int **)(param_1 + 0x58);
      if (uVar1 < uVar1 + (longlong)iVar4 * 2) {
        **(int **)(param_1 + 0x58) = iVar4 + -1;
        psVar2 = (short *)**(longlong **)(param_1 + 0x40);
        **(longlong **)(param_1 + 0x40) = (longlong)(psVar2 + 1);
        *psVar2 = param_2;
        goto code_r0x0001806a73e8;
      }
    }
    if (*(longlong *)(param_1 + 0x90) != 0) {
      if (**(longlong **)(param_1 + 0x18) == param_1 + 0x80) {
        _setg___basic_streambuf__WU__char_traits__W_std___std__IEAAXPEA_W00_Z
                  (param_1,*(undefined8 *)(param_1 + 0x68),*(undefined8 *)(param_1 + 0x68),
                   *(undefined8 *)(param_1 + 0x70));
      }
      if (*(longlong *)(param_1 + 0x78) == 0) {
        fputwc(param_2,*(undefined8 *)(param_1 + 0x90));
      }
      else {
        uStack_40 = 0xf;
        pppuStack_58 = (undefined8 ****)0x0;
        uStack_48 = 8;
        uStack_50 = 0;
        sStack_78 = param_2;
code_r0x0001806a7230:
        pppuStack_90 = &pppuStack_58;
        if (0xf < uStack_40) {
          pppuStack_90 = pppuStack_58;
        }
        puStack_88 = (undefined1 *)((longlong)pppuStack_90 + uStack_48);
        plStack_80 = alStack_68;
        ppsStack_98 = &psStack_70;
        iVar4 = _out___codecvt__WDH_std__QEBAHAEAHPEB_W1AEAPEB_WPEAD3AEAPEAD_Z
                          (*(undefined8 *)(param_1 + 0x78),param_1 + 0x84,&sStack_78,auStack_76);
        if (iVar4 < 0) goto code_r0x0001806a73d5;
        if (iVar4 < 2) {
          ppppuVar6 = &pppuStack_58;
          if (0xf < uStack_40) {
            ppppuVar6 = (undefined8 ****)pppuStack_58;
          }
          lVar7 = alStack_68[0] - (longlong)ppppuVar6;
          if (lVar7 != 0) {
            ppppuVar6 = &pppuStack_58;
            if (0xf < uStack_40) {
              ppppuVar6 = (undefined8 ****)pppuStack_58;
            }
            lVar5 = fwrite(ppppuVar6,1,lVar7,*(undefined8 *)(param_1 + 0x90));
            if (lVar7 != lVar5) goto code_r0x0001806a73d5;
          }
          *(undefined1 *)(param_1 + 0x82) = 1;
          if (psStack_70 != &sStack_78) goto code_r0x0001806a73d5;
          if (lVar7 == 0) {
            if (0x1f < uStack_48) goto code_r0x0001806a73d5;
            if (-uStack_48 - 1 < 9) {
              __Xlength_error_std__YAXPEBD_Z(&UNK_1807c5848);
              pcVar3 = (code *)swi(3);
              (*pcVar3)();
              return;
            }
            uVar1 = uStack_48 + 8;
            if (uVar1 == 0xffffffffffffffff) {
              __Xlength_error_std__YAXPEBD_Z(&UNK_1807c5848);
              pcVar3 = (code *)swi(3);
              (*pcVar3)();
              return;
            }
            if (uStack_40 < uVar1) {
              FUN_180578230(&pppuStack_58,uVar1);
              if (uVar1 == 0) goto code_r0x0001806a7230;
            }
            else if (uVar1 == 0) {
              uStack_48 = 0;
              ppppuVar6 = &pppuStack_58;
              if (0xf < uStack_40) {
                ppppuVar6 = (undefined8 ****)pppuStack_58;
              }
              *(undefined1 *)ppppuVar6 = 0;
              goto code_r0x0001806a7230;
            }
            ppppuVar6 = &pppuStack_58;
            if (0xf < uStack_40) {
              ppppuVar6 = (undefined8 ****)pppuStack_58;
            }
            *(undefined8 *)(uStack_48 + (longlong)ppppuVar6) = 0;
            ppppuVar6 = &pppuStack_58;
            if (0xf < uStack_40) {
              ppppuVar6 = (undefined8 ****)pppuStack_58;
            }
            uStack_48 = uVar1;
            *(undefined1 *)(uVar1 + (longlong)ppppuVar6) = 0;
          }
          goto code_r0x0001806a7230;
        }
        if (iVar4 == 3) {
          fputwc(sStack_78,*(undefined8 *)(param_1 + 0x90));
        }
code_r0x0001806a73d5:
        if (0xf < uStack_40) {
          __3_YAXPEAX_Z(pppuStack_58);
        }
      }
    }
  }
code_r0x0001806a73e8:
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_b8);
  return;
}

