
/* WARNING: Removing unreachable block (ram,0x000180643344) */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180643300(undefined8 ***param_1)

{
  char cVar1;
  int iVar2;
  undefined4 uVar3;
  longlong lVar4;
  undefined8 ***pppuVar5;
  undefined8 *puVar6;
  undefined8 uVar7;
  undefined8 **ppuVar8;
  undefined2 *puVar9;
  undefined8 ***pppuVar10;
  undefined1 *puVar11;
  undefined *puVar12;
  undefined4 extraout_XMM0_Da;
  undefined1 auStack_f8 [32];
  undefined4 uStack_d8;
  undefined1 *puStack_d0;
  undefined8 uStack_c8;
  undefined8 **appuStack_c0 [2];
  undefined8 *puStack_b0;
  undefined8 *puStack_a8;
  undefined2 uStack_a0;
  undefined6 uStack_9e;
  undefined8 uStack_90;
  ulonglong uStack_88;
  undefined1 uStack_80;
  undefined7 uStack_7f;
  undefined8 uStack_70;
  ulonglong uStack_68;
  undefined8 **appuStack_60 [3];
  ulonglong uStack_48;
  undefined8 auStack_40 [3];
  ulonglong uStack_28;
  ulonglong uStack_20;
  
  uStack_c8 = 0xfffffffffffffffe;
  uStack_20 = _DAT_1808559e0 ^ (ulonglong)auStack_f8;
  puStack_a8 = (undefined8 **)0x7;
  puStack_b0 = (undefined8 **)0x0;
  appuStack_c0[0] = (undefined8 **)((ulonglong)appuStack_c0[0] & 0xffffffffffff0000);
  iVar2 = FUN_18058ca30(appuStack_c0);
  if (iVar2 == 0) {
    FUN_180583420(appuStack_60,appuStack_c0,&UNK_1807ca7c8);
    pppuVar5 = appuStack_60;
    if (7 < uStack_48) {
      pppuVar5 = (undefined8 ***)appuStack_60[0];
    }
    FUN_18058d1f0(&uStack_a0,pppuVar5);
    puVar9 = &uStack_a0;
    if (7 < uStack_88) {
      puVar9 = (undefined2 *)CONCAT62(uStack_9e,uStack_a0);
    }
    iVar2 = _waccess(puVar9,0);
    if (iVar2 == -1) {
      if (7 < uStack_88) {
        __3_YAXPEAX_Z(CONCAT62(uStack_9e,uStack_a0));
      }
      pppuVar5 = (undefined8 ***)FUN_18058cb30(&uStack_a0);
      if (param_1 != pppuVar5) {
        if ((undefined8 **)0x7 < param_1[3]) {
          __3_YAXPEAX_Z(*param_1);
        }
        param_1[3] = (undefined8 **)0x7;
        param_1[2] = (undefined8 **)0x0;
        *(undefined2 *)param_1 = 0;
        pppuVar10 = param_1;
code_r0x0001806434ac:
        FUN_180582320(pppuVar10,pppuVar5);
      }
code_r0x0001806434b4:
      if (7 < uStack_88) {
        __3_YAXPEAX_Z(CONCAT62(uStack_9e,uStack_a0));
      }
      FUN_180582390(appuStack_c0,&UNK_1807de2a8,0xb);
      pppuVar5 = appuStack_c0;
      if ((undefined8 **)0x7 < puStack_a8) {
        pppuVar5 = (undefined8 ***)appuStack_c0[0];
      }
      cVar1 = FUN_18058e0f0(pppuVar5);
      if (cVar1 == '\0') {
        pppuVar5 = appuStack_c0;
        if ((undefined8 **)0x7 < puStack_a8) {
          pppuVar5 = (undefined8 ***)appuStack_c0[0];
        }
        puVar6 = (undefined8 *)FUN_1806ab720(&uStack_a0,pppuVar5);
        if (0xf < (ulonglong)puVar6[3]) {
          puVar6 = (undefined8 *)*puVar6;
        }
        printf(&UNK_1807e3fd0,puVar6);
        if (0xf < uStack_88) {
          __3_YAXPEAX_Z(CONCAT62(uStack_9e,uStack_a0));
        }
      }
      else {
        uVar7 = FUN_180583420(auStack_40,appuStack_c0,&UNK_1807c92bc);
        pppuVar5 = (undefined8 ***)FUN_180583510(&uStack_a0,uVar7,&UNK_1807ea850);
        if (appuStack_c0 != pppuVar5) {
          if ((undefined8 **)0x7 < puStack_a8) {
            __3_YAXPEAX_Z(appuStack_c0[0]);
          }
          puStack_a8 = (undefined8 *)0x7;
          puStack_b0 = (undefined8 *)0x0;
          appuStack_c0[0] = (undefined8 **)((ulonglong)appuStack_c0[0] & 0xffffffffffff0000);
          if (pppuVar5[3] < (undefined8 **)0x8) {
            if ((longlong)pppuVar5[2] + 1 != 0) {
              memmove(appuStack_c0,pppuVar5,((longlong)pppuVar5[2] + 1) * 2);
            }
          }
          else {
            appuStack_c0[0] = *pppuVar5;
            *pppuVar5 = (undefined8 **)0x0;
          }
          puStack_b0 = pppuVar5[2];
          puStack_a8 = pppuVar5[3];
          pppuVar5[3] = (undefined8 **)0x7;
          pppuVar5[2] = (undefined8 **)0x0;
          *(undefined2 *)pppuVar5 = 0;
        }
        if (7 < uStack_88) {
          __3_YAXPEAX_Z(CONCAT62(uStack_9e,uStack_a0));
        }
        uStack_88 = 7;
        uStack_90 = 0;
        uStack_a0 = 0;
        if (7 < uStack_28) {
          __3_YAXPEAX_Z(auStack_40[0]);
        }
        pppuVar5 = appuStack_c0;
        if ((undefined8 **)0x7 < puStack_a8) {
          pppuVar5 = (undefined8 ***)appuStack_c0[0];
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
        iVar2 = FUN_180642ff0(0x180879360,pppuVar5);
        if (iVar2 == 0) {
          FUN_180644980(extraout_XMM0_Da,&uStack_80);
          puVar11 = &uStack_80;
          if (0xf < uStack_68) {
            puVar11 = (undefined1 *)CONCAT71(uStack_7f,uStack_80);
          }
          puVar6 = (undefined8 *)FUN_1806ab460(auStack_40,puVar11);
          if (7 < (ulonglong)puVar6[3]) {
            puVar6 = (undefined8 *)*puVar6;
          }
          cVar1 = FUN_18058e0f0(puVar6);
          if (7 < uStack_28) {
            __3_YAXPEAX_Z(auStack_40[0]);
          }
          if ((cVar1 == '\0') && (cVar1 = FUN_18057a5b0(4), cVar1 != '\0')) {
            puVar11 = &uStack_80;
            if (0xf < uStack_68) {
              puVar11 = (undefined1 *)CONCAT71(uStack_7f,uStack_80);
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
            uStack_d8 = 0x78;
            puStack_d0 = puVar11;
            FUN_18057a4b0(0x180879360,4,&UNK_1807e40a0,&UNK_1807e4010);
          }
          ppuVar8 = (undefined8 **)CreateEventW(0,0,0,0);
          param_1[5] = ppuVar8;
          if (ppuVar8 == (undefined8 **)0x0) {
            cVar1 = FUN_18057a5b0(4);
            if (cVar1 != '\0') {
              uVar3 = GetLastError();
              uVar7 = FUN_18057a310();
              puStack_d0 = (undefined1 *)CONCAT44(puStack_d0._4_4_,uVar3);
              uStack_d8 = 0x81;
              puVar12 = &UNK_1807e3eb0;
code_r0x00018064381e:
              FUN_18057a4b0(uVar7,4,puVar12,&UNK_1807e4010);
            }
          }
          else {
            if ((uRam00000001809767c0 & 1) == 0) {
              uRam00000001809767c0 = uRam00000001809767c0 | 1;
              uRam00000001809767a8 = 7;
              uRam00000001809767a0 = 0;
              uRam0000000180976790 = 0;
              uRam00000001809767b0 = 0;
              uRam00000001809767b8 = 0;
              FUN_180745c88(&UNK_18075ee10);
            }
            puStack_d0 = (undefined1 *)0x0;
            uStack_d8 = 0;
            ppuVar8 = (undefined8 **)_beginthreadex(0,0,FUN_180643240,0x180976790);
            param_1[4] = ppuVar8;
            if (ppuVar8 != (undefined8 **)0x0) {
              if (0xf < uStack_68) {
                __3_YAXPEAX_Z(CONCAT71(uStack_7f,uStack_80));
              }
              uStack_68 = 0xf;
              uStack_70 = 0;
              uStack_80 = 0;
              if (7 < uStack_48) {
                __3_YAXPEAX_Z(appuStack_60[0]);
              }
              goto code_r0x000180643942;
            }
            cVar1 = FUN_18057a5b0(4);
            if (cVar1 != '\0') {
              uVar3 = GetLastError();
              uVar7 = FUN_18057a310();
              puStack_d0 = (undefined1 *)CONCAT44(puStack_d0._4_4_,uVar3);
              uStack_d8 = 0x88;
              puVar12 = &UNK_1807e3ed0;
              goto code_r0x00018064381e;
            }
          }
          if (0xf < uStack_68) {
            __3_YAXPEAX_Z(CONCAT71(uStack_7f,uStack_80));
          }
          uStack_68 = 0xf;
          uStack_70 = 0;
          uStack_80 = 0;
        }
        else {
          pppuVar5 = appuStack_c0;
          if ((undefined8 **)0x7 < puStack_a8) {
            pppuVar5 = (undefined8 ***)appuStack_c0[0];
          }
          puVar6 = (undefined8 *)FUN_1806ab720(auStack_40,pppuVar5);
          if (0xf < (ulonglong)puVar6[3]) {
            puVar6 = (undefined8 *)*puVar6;
          }
          printf(&UNK_1807e3fe8,puVar6,iVar2);
          if (0xf < uStack_28) {
            __3_YAXPEAX_Z(auStack_40[0]);
          }
        }
      }
    }
    else {
      if (7 < uStack_88) {
        __3_YAXPEAX_Z(CONCAT62(uStack_9e,uStack_a0));
      }
      if (param_1 != appuStack_c0) {
        FUN_180582500(param_1,appuStack_c0,0,0xffffffffffffffff);
      }
      lVar4 = FUN_18058fe50(appuStack_c0,&UNK_1807c92bc);
      if (lVar4 != -1) {
        pppuVar5 = (undefined8 ***)FUN_1805818d0(appuStack_c0,&uStack_a0,0,lVar4);
        if (appuStack_c0 != pppuVar5) {
          if ((undefined8 **)0x7 < puStack_a8) {
            __3_YAXPEAX_Z(appuStack_c0[0]);
          }
          puStack_a8 = (undefined8 **)0x7;
          puStack_b0 = (undefined8 **)0x0;
          appuStack_c0[0] = (undefined8 **)((ulonglong)appuStack_c0[0] & 0xffffffffffff0000);
          pppuVar10 = appuStack_c0;
          goto code_r0x0001806434ac;
        }
        goto code_r0x0001806434b4;
      }
      printf(&UNK_1807e3fb8);
    }
    if (7 < uStack_48) {
      __3_YAXPEAX_Z(appuStack_60[0]);
    }
  }
  FUN_180643980(param_1);
code_r0x000180643942:
  if ((undefined8 **)0x7 < puStack_a8) {
    __3_YAXPEAX_Z(appuStack_c0[0]);
  }
  FUN_180745b60(uStack_20 ^ (ulonglong)auStack_f8);
  return;
}

