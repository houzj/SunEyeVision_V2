
/* WARNING: Removing unreachable block (ram,0x0001805b64ea) */
/* WARNING: Removing unreachable block (ram,0x0001805b65e7) */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805b64a0(longlong param_1,undefined8 *param_2,longlong param_3)

{
  ulonglong uVar1;
  char cVar2;
  uint uVar3;
  byte *pbVar4;
  undefined8 *puVar5;
  undefined8 uVar6;
  undefined8 ****ppppuVar7;
  undefined8 *puVar8;
  byte *pbVar9;
  longlong lVar10;
  undefined1 auStack_b8 [32];
  undefined4 uStack_98;
  undefined8 *puStack_90;
  undefined8 uStack_88;
  undefined8 ***apppuStack_80 [2];
  longlong lStack_70;
  ulonglong uStack_68;
  undefined8 auStack_60 [3];
  ulonglong uStack_48;
  ulonglong uStack_40;
  
  uStack_88 = 0xfffffffffffffffe;
  uStack_40 = _DAT_1808559e0 ^ (ulonglong)auStack_b8;
  if (param_2[2] != 0) {
    uVar1 = param_2[3];
    puVar5 = param_2;
    if (0xf < uVar1) {
      puVar5 = (undefined8 *)*param_2;
    }
    pbVar9 = (byte *)((longlong)puVar5 + param_2[2] + -1);
    while( true ) {
      if (*pbVar9 == 0x5c) {
        uVar3 = 0;
        if (*pbVar9 != UNK_1807c95b8) {
          uVar3 = -(uint)(*pbVar9 < UNK_1807c95b8) | 1;
        }
        if (uVar3 == 0) {
          puVar5 = param_2;
          if (0xf < uVar1) {
            puVar5 = (undefined8 *)*param_2;
          }
          lVar10 = (longlong)pbVar9 - (longlong)puVar5;
          goto code_r0x0001805b654a;
        }
      }
      pbVar4 = (byte *)func_0x000180577f10(param_2);
      if (pbVar9 == pbVar4) break;
      pbVar9 = pbVar9 + -1;
    }
  }
  lVar10 = -1;
code_r0x0001805b654a:
  if ((lVar10 == -1) &&
     (lVar10 = FUN_1805821c0(param_2,&UNK_1807cfb78,0xffffffffffffffff,1), lVar10 == -1)) {
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 != '\0') {
      if (0xf < (ulonglong)param_2[3]) {
        param_2 = (undefined8 *)*param_2;
      }
      uVar6 = FUN_18057a310();
      uStack_98 = 0x235;
      puStack_90 = param_2;
      FUN_18057a4b0(uVar6,4,&UNK_1807cfc80,&UNK_1807cfb80);
    }
  }
  else {
    FUN_1805815f0(param_2,apppuStack_80,lVar10 + 1,0xffffffffffffffff);
    if (lStack_70 != 0) {
      ppppuVar7 = apppuStack_80;
      if (0xf < uStack_68) {
        ppppuVar7 = (undefined8 ****)apppuStack_80[0];
      }
      pbVar9 = (byte *)((longlong)ppppuVar7 + lStack_70 + -1);
      while( true ) {
        if (*pbVar9 == 0x2e) {
          uVar3 = 0;
          if (*pbVar9 != UNK_1807cfcb0) {
            uVar3 = -(uint)(*pbVar9 < UNK_1807cfcb0) | 1;
          }
          if (uVar3 == 0) {
            ppppuVar7 = apppuStack_80;
            if (0xf < uStack_68) {
              ppppuVar7 = (undefined8 ****)apppuStack_80[0];
            }
            if ((longlong)pbVar9 - (longlong)ppppuVar7 != -1) {
              puVar8 = (undefined8 *)
                       FUN_1805815f0(apppuStack_80,auStack_60,0,
                                     (longlong)pbVar9 - (longlong)ppppuVar7);
              puVar5 = (undefined8 *)(param_1 + 0x150);
              if (puVar5 != puVar8) {
                if (0xf < *(ulonglong *)(param_1 + 0x168)) {
                  __3_YAXPEAX_Z(*puVar5);
                }
                *(undefined8 *)(param_1 + 0x168) = 0xf;
                *(undefined8 *)(param_1 + 0x160) = 0;
                *(undefined1 *)puVar5 = 0;
                if ((ulonglong)puVar8[3] < 0x10) {
                  if (puVar8[2] != -1) {
                    memmove(puVar5,puVar8);
                  }
                }
                else {
                  *puVar5 = *puVar8;
                  *puVar8 = 0;
                }
                *(undefined8 *)(param_1 + 0x160) = puVar8[2];
                *(undefined8 *)(param_1 + 0x168) = puVar8[3];
                puVar8[3] = 0xf;
                puVar8[2] = 0;
                *(undefined1 *)puVar8 = 0;
              }
              if (0xf < uStack_48) {
                __3_YAXPEAX_Z(auStack_60[0]);
              }
              goto code_r0x0001805b6713;
            }
            break;
          }
        }
        pbVar4 = (byte *)func_0x000180577f10(apppuStack_80);
        if (pbVar9 == pbVar4) break;
        pbVar9 = pbVar9 + -1;
      }
    }
    if ((undefined8 ****)(param_1 + 0x150) != apppuStack_80) {
      FUN_180577f30((undefined8 ****)(param_1 + 0x150),apppuStack_80,0,0xffffffffffffffff);
    }
code_r0x0001805b6713:
    if ((undefined8 *)(param_1 + 0x10) != param_2) {
      FUN_180577f30((undefined8 *)(param_1 + 0x10),param_2,0,0xffffffffffffffff);
    }
    if (param_1 + 0x58 != param_3) {
      FUN_180577f30(param_1 + 0x58,param_3,0,0xffffffffffffffff);
    }
    *(undefined8 *)(param_1 + 0x174) = 0;
    *(undefined1 *)(param_1 + 0x7c) = 1;
    if ((uRam0000000180879578 & 1) == 0) {
      uRam0000000180879578 = uRam0000000180879578 | 1;
      FUN_1805a6e80();
      FUN_180745c88(&UNK_18075e9f0);
    }
    if (lRam0000000180879478 != 0) {
      SetEvent();
    }
    if (0xf < uStack_68) {
      __3_YAXPEAX_Z(apppuStack_80[0]);
    }
  }
  FUN_180745b60(uStack_40 ^ (ulonglong)auStack_b8);
  return;
}

