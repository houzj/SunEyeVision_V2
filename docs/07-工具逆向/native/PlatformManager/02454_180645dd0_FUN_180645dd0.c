
/* WARNING: Removing unreachable block (ram,0x000180645e53) */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180645dd0(longlong param_1,undefined8 *param_2,undefined1 *param_3,undefined1 *param_4)

{
  ulonglong uVar1;
  undefined1 uVar2;
  code *pcVar3;
  int iVar4;
  undefined8 ******ppppppuVar5;
  undefined1 auStack_128 [32];
  undefined1 **ppuStack_108;
  undefined8 *****pppppuStack_100;
  undefined1 *puStack_f8;
  undefined8 *****pppppuStack_f0;
  undefined1 *puStack_e8;
  undefined *puStack_e0;
  undefined8 *****pppppuStack_d8;
  undefined4 uStack_d0;
  undefined8 uStack_c8;
  undefined *apuStack_c0 [3];
  undefined *apuStack_a8 [3];
  undefined8 *****apppppuStack_90 [2];
  ulonglong uStack_80;
  ulonglong uStack_78;
  undefined8 *****pppppuStack_70;
  undefined1 uStack_68;
  ulonglong uStack_60;
  ulonglong uStack_58;
  ulonglong uStack_50;
  
  uStack_c8 = 0xfffffffffffffffe;
  uStack_50 = _DAT_1808559e0 ^ (ulonglong)auStack_128;
  uStack_d0 = 0;
  uStack_58 = 0xf;
  uStack_78 = 0xf;
  uStack_80 = 0;
  apppppuStack_90[0] = (undefined8 *****)((ulonglong)apppppuStack_90[0] & 0xffffffffffffff00);
  if (*(char *)(param_1 + 0x5c) == '\0') {
    *(undefined4 *)(param_1 + 0x58) = uRam00000001808793cc;
  }
  pppppuStack_70 = (undefined8 ******)0x0;
  uStack_60 = 8;
  uStack_68 = 0;
  *(undefined8 *)(param_1 + 0x60) = 0;
  puStack_e8 = param_3;
  do {
    if (puStack_e8 == param_4) {
      param_2[3] = 0xf;
      param_2[2] = 0;
      *(undefined1 *)param_2 = 0;
      if (uStack_78 < 0x10) {
        if (uStack_80 != 0xffffffffffffffff) {
          memmove(param_2,apppppuStack_90);
        }
      }
      else {
        *param_2 = apppppuStack_90[0];
        apppppuStack_90[0] = (undefined8 ******)0x0;
      }
      param_2[2] = uStack_80;
      param_2[3] = uStack_78;
code_r0x0001806461e0:
      uStack_78 = 0xf;
      uStack_80 = 0;
      apppppuStack_90[0] = (undefined8 *****)((ulonglong)apppppuStack_90[0] & 0xffffffffffffff00);
      if (0xf < uStack_58) {
        __3_YAXPEAX_Z(pppppuStack_70);
      }
      FUN_180745b60(uStack_50 ^ (ulonglong)auStack_128);
      return;
    }
    ppppppuVar5 = &pppppuStack_70;
    if (0xf < uStack_58) {
      ppppppuVar5 = (undefined8 ******)pppppuStack_70;
    }
    puStack_f8 = (undefined1 *)(uStack_60 + (longlong)ppppppuVar5);
    pppppuStack_f0 = &pppppuStack_d8;
    ppuStack_108 = &puStack_e8;
    pppppuStack_100 = ppppppuVar5;
    iVar4 = _out___codecvt__WDH_std__QEBAHAEAHPEB_W1AEAPEB_WPEAD3AEAPEAD_Z
                      (*(undefined8 *)(param_1 + 8),param_1 + 0x58,puStack_e8,param_4);
    if (iVar4 < 0) {
code_r0x000180646113:
      if (*(char *)(param_1 + 0x5d) == '\0') {
        puStack_e0 = &UNK_1807e4370;
        __0exception_std__QEAA_AEBQEBD_Z(apuStack_c0,&puStack_e0);
        apuStack_c0[0] = &UNK_1807e4ad8;
        func_0x0001807464e2(apuStack_c0,&UNK_18084e460);
        pcVar3 = (code *)swi(3);
        (*pcVar3)();
        return;
      }
      param_2[3] = 0xf;
      param_2[2] = 0;
      *(undefined1 *)param_2 = 0;
      FUN_180577f30(param_2,param_1 + 0x18,0,0xffffffffffffffff);
      if (0xf < uStack_78) {
        __3_YAXPEAX_Z(apppppuStack_90[0]);
      }
      goto code_r0x0001806461e0;
    }
    if (iVar4 < 2) {
      if (ppppppuVar5 < pppppuStack_d8) {
        FUN_180581e20(apppppuStack_90,ppppppuVar5,(longlong)pppppuStack_d8 - (longlong)ppppppuVar5);
      }
      else {
        if (0xf < uStack_60) {
          if (*(char *)(param_1 + 0x5d) == '\0') {
            puStack_e0 = &UNK_1807e4370;
            __0exception_std__QEAA_AEBQEBD_Z(apuStack_a8,&puStack_e0);
            apuStack_a8[0] = &UNK_1807e4ad8;
            func_0x0001807464e2(apuStack_a8,&UNK_18084e460);
            pcVar3 = (code *)swi(3);
            (*pcVar3)();
            return;
          }
          param_2[3] = 0xf;
          param_2[2] = 0;
          *(undefined1 *)param_2 = 0;
          FUN_180577f30(param_2,param_1 + 0x18,0,0xffffffffffffffff);
          if (0xf < uStack_78) {
            __3_YAXPEAX_Z(apppppuStack_90[0]);
          }
          goto code_r0x0001806461e0;
        }
        if (-uStack_60 - 1 < 9) {
          __Xlength_error_std__YAXPEBD_Z(&UNK_1807c5848);
          pcVar3 = (code *)swi(3);
          (*pcVar3)();
          return;
        }
        uVar1 = uStack_60 + 8;
        if (uVar1 == 0xffffffffffffffff) {
          __Xlength_error_std__YAXPEBD_Z(&UNK_1807c5848);
          pcVar3 = (code *)swi(3);
          (*pcVar3)();
          return;
        }
        if (uStack_58 < uVar1) {
          FUN_180578230(&pppppuStack_70);
code_r0x000180646003:
          if (uVar1 == 0) goto code_r0x00018064603a;
        }
        else if (uVar1 == 0) {
          uStack_60 = 0;
          ppppppuVar5 = &pppppuStack_70;
          if (0xf < uStack_58) {
            ppppppuVar5 = (undefined8 ******)pppppuStack_70;
          }
          *(undefined1 *)ppppppuVar5 = 0;
          goto code_r0x000180646003;
        }
        ppppppuVar5 = &pppppuStack_70;
        if (0xf < uStack_58) {
          ppppppuVar5 = (undefined8 ******)pppppuStack_70;
        }
        *(undefined8 *)(uStack_60 + (longlong)ppppppuVar5) = 0;
        ppppppuVar5 = &pppppuStack_70;
        if (0xf < uStack_58) {
          ppppppuVar5 = (undefined8 ******)pppppuStack_70;
        }
        uStack_60 = uVar1;
        *(undefined1 *)((longlong)ppppppuVar5 + uVar1) = 0;
      }
    }
    else {
      if (iVar4 != 3) goto code_r0x000180646113;
      for (; puStack_e8 != param_4; puStack_e8 = puStack_e8 + 2) {
        uVar2 = *puStack_e8;
        if (-uStack_80 - 1 < 2) {
          __Xlength_error_std__YAXPEBD_Z(&UNK_1807c5848);
          pcVar3 = (code *)swi(3);
          (*pcVar3)();
          return;
        }
        uVar1 = uStack_80 + 1;
        if (uVar1 == 0xffffffffffffffff) {
          __Xlength_error_std__YAXPEBD_Z(&UNK_1807c5848);
          pcVar3 = (code *)swi(3);
          (*pcVar3)();
          return;
        }
        if (uStack_78 < uVar1) {
          FUN_180578230(apppppuStack_90,uVar1,uStack_80);
code_r0x000180645f34:
          if (uVar1 != 0) goto code_r0x000180645f42;
        }
        else {
          if (uVar1 == 0) {
            ppppppuVar5 = apppppuStack_90;
            if (0xf < uStack_78) {
              ppppppuVar5 = (undefined8 ******)apppppuStack_90[0];
            }
            uStack_80 = uVar1;
            *(undefined1 *)ppppppuVar5 = 0;
            goto code_r0x000180645f34;
          }
code_r0x000180645f42:
          ppppppuVar5 = apppppuStack_90;
          if (0xf < uStack_78) {
            ppppppuVar5 = (undefined8 ******)apppppuStack_90[0];
          }
          *(undefined1 *)(uStack_80 + (longlong)ppppppuVar5) = uVar2;
          ppppppuVar5 = apppppuStack_90;
          if (0xf < uStack_78) {
            ppppppuVar5 = (undefined8 ******)apppppuStack_90[0];
          }
          uStack_80 = uVar1;
          *(undefined1 *)(uVar1 + (longlong)ppppppuVar5) = 0;
        }
      }
    }
code_r0x00018064603a:
    *(longlong *)(param_1 + 0x60) = (longlong)puStack_e8 - (longlong)param_3 >> 1;
  } while( true );
}

