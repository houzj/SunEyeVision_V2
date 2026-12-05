
int FUN_180008268(undefined8 *param_1,undefined8 param_2,undefined8 *param_3,undefined8 param_4,
                 undefined8 *param_5,undefined8 param_6)

{
  undefined8 *puVar1;
  ulonglong uVar2;
  uint uVar3;
  uint uVar4;
  int iVar5;
  byte *pbVar6;
  longlong lVar7;
  ulonglong uVar8;
  undefined8 **ppuVar9;
  longlong *plVar10;
  uint uVar11;
  int iVar12;
  undefined8 **ppuVar13;
  longlong lVar14;
  undefined8 uStack_f8;
  int iStack_f0;
  uint uStack_ec;
  undefined8 uStack_e8;
  uint uStack_e0;
  uint uStack_dc;
  uint uStack_d8;
  longlong lStack_d0;
  uint uStack_c8;
  byte *pbStack_c0;
  byte *pbStack_b8;
  longlong lStack_a8;
  undefined8 *apuStack_a0 [15];
  
  pbVar6 = (byte *)func_0x0001807466ac(1,0x100);
  if (pbVar6 != (byte *)0x0) {
    pbStack_b8 = pbVar6;
    pbStack_c0 = (byte *)func_0x0001807466ac(1,0x100);
    if (pbStack_c0 != (byte *)0x0) {
      uVar3 = (*pcRam0000000180853620)(param_2);
      uVar4 = (*pcRam0000000180853620)(param_4);
      uStack_d8 = uVar4;
      if (uVar4 < uVar3) {
        uStack_d8 = uVar3;
      }
      if ((uVar3 < 0x101) && (uVar4 < 0x101)) {
        (*pcRam0000000180853628)(param_2,pbVar6 + (uStack_d8 - uVar3));
        (*pcRam0000000180853628)(param_4,pbStack_c0 + (uStack_d8 - uVar4));
        uVar8 = 0;
        plVar10 = &lStack_a8;
        lVar14 = 0x10;
        do {
          lVar7 = FUN_180008c98();
          *plVar10 = lVar7;
          if (lVar7 == 0) {
            if ((int)uVar8 != 0) {
              plVar10 = &lStack_a8;
              do {
                FUN_180008ce4(*plVar10);
                plVar10 = plVar10 + 1;
                uVar8 = uVar8 - 1;
              } while (uVar8 != 0);
            }
            iVar5 = 0xd;
            goto code_r0x000180008741;
          }
          uVar3 = (int)uVar8 + 1;
          uVar8 = (ulonglong)uVar3;
          plVar10 = plVar10 + 1;
        } while (uVar3 < 0x10);
        iVar5 = (*pcRam00000001808536b0)(param_6,&uStack_f8);
        if (iVar5 == 0) {
          iVar5 = (*pcRam00000001808535a0)(&uStack_e8);
          if (iVar5 == 0) {
            iVar5 = (*pcRam00000001808536b8)(uStack_e8,param_6);
            if ((((((iVar5 == 0) &&
                   (iVar5 = (*pcRam0000000180853698)(*param_1,uStack_e8,param_6,*apuStack_a0[0]),
                   iVar5 == 0)) &&
                  (iVar5 = (*pcRam0000000180853698)(param_1[1],uStack_e8,param_6,apuStack_a0[0][1]),
                  iVar5 == 0)) &&
                 ((iVar5 = (*pcRam0000000180853698)(param_1[2],uStack_e8,param_6,apuStack_a0[0][2]),
                  iVar5 == 0 &&
                  (iVar5 = (*pcRam0000000180853698)(*param_3,uStack_e8,param_6,*apuStack_a0[3]),
                  iVar5 == 0)))) &&
                ((iVar5 = (*pcRam0000000180853698)(param_3[1],uStack_e8,param_6,apuStack_a0[3][1]),
                 iVar5 == 0 &&
                 ((iVar5 = (*pcRam0000000180853698)(param_3[2],uStack_e8,param_6,apuStack_a0[3][2]),
                  iVar5 == 0 &&
                  (iVar5 = FUN_180009530(apuStack_a0[0],apuStack_a0[1],param_6,uStack_f8),
                  iVar5 == 0)))))) &&
               ((iVar5 = FUN_180008d14(apuStack_a0[0],apuStack_a0[1],apuStack_a0[2],param_6,
                                       uStack_f8), iVar5 == 0 &&
                ((iVar5 = FUN_180009530(apuStack_a0[3],apuStack_a0[7],param_6,uStack_f8), iVar5 == 0
                 && (iVar5 = FUN_180008d14(apuStack_a0[3],apuStack_a0[7],apuStack_a0[0xb],param_6,
                                           uStack_f8), iVar5 == 0)))))) {
              uVar3 = 1;
              ppuVar9 = apuStack_a0 + 4;
              do {
                uVar4 = 1;
                ppuVar13 = ppuVar9;
                do {
                  iVar5 = FUN_180008d14(ppuVar9[-4],(&lStack_a8)[uVar4 << 2],*ppuVar13,param_6,
                                        uStack_f8);
                  if (iVar5 != 0) goto code_r0x0001800086ef;
                  uVar4 = uVar4 + 1;
                  ppuVar13 = ppuVar13 + 4;
                } while (uVar4 < 4);
                uVar3 = uVar3 + 1;
                ppuVar9 = ppuVar9 + 1;
              } while (uVar3 < 4);
              iStack_f0 = 1;
              iVar12 = 3;
              uVar8 = (ulonglong)*pbStack_b8;
              lStack_d0 = (longlong)pbStack_b8 - (longlong)pbStack_c0;
              pbVar6 = pbStack_c0 + -1;
              uStack_ec = 0xffffffff;
              iVar5 = iStack_f0;
              uVar3 = 0xffffffff;
              uVar4 = (uint)*pbStack_c0;
code_r0x00018000858b:
              iVar12 = iVar12 + 1;
              if (iVar12 == 4) {
                uVar3 = uVar3 + 1;
                pbVar6 = pbVar6 + 1;
                uStack_ec = uVar3;
                if (uVar3 == uStack_d8) {
                  iVar5 = FUN_180008100(param_5,param_6,uStack_f8);
                  goto code_r0x0001800086ef;
                }
                uVar8 = (ulonglong)pbVar6[lStack_d0];
                uVar4 = (uint)*pbVar6;
                iVar12 = 0;
              }
              uVar2 = uVar8 >> 6;
              uStack_c8 = (uint)uVar2 & 3;
              uStack_dc = ((uint)uVar8 & 0x3f) << 2;
              uVar8 = (ulonglong)uStack_dc;
              uStack_e0 = (uVar4 & 0x3f) << 2;
              uVar11 = uVar4 >> 6 & 3;
              if ((((uVar2 & 3) != 0) || (uVar11 != 0)) || (uVar4 = uStack_e0, iVar5 != 1)) {
                if (iVar5 == 0) {
                  iVar5 = FUN_180009530(param_5,param_5,param_6,uStack_f8);
                  if ((iVar5 != 0) ||
                     (iVar5 = FUN_180009530(param_5,param_5,param_6,uStack_f8), iVar5 != 0))
                  goto code_r0x0001800086ef;
                  uVar8 = (ulonglong)uStack_dc;
                  iVar5 = iStack_f0;
                  uVar3 = uStack_ec;
                }
                if ((uStack_c8 != 0) || (uVar4 = uStack_e0, uVar11 != 0)) {
                  if (iVar5 == 1) {
                    iStack_f0 = 0;
                    puVar1 = (undefined8 *)(&lStack_a8)[uStack_c8 + uVar11 * 4];
                    iVar5 = (*pcRam00000001808535c0)(*puVar1,*param_5);
                    if ((iVar5 != 0) ||
                       (iVar5 = (*pcRam00000001808535c0)(puVar1[1],param_5[1]), iVar5 != 0))
                    goto code_r0x0001800086ef;
                    iVar5 = (*pcRam00000001808535c0)(puVar1[2],param_5[2]);
                  }
                  else {
                    iVar5 = FUN_180008d14(param_5,(&lStack_a8)[uStack_c8 + uVar11 * 4],param_5,
                                          param_6,uStack_f8);
                  }
                  if (iVar5 != 0) goto code_r0x0001800086ef;
                  uVar8 = (ulonglong)uStack_dc;
                  iVar5 = iStack_f0;
                  uVar3 = uStack_ec;
                  uVar4 = uStack_e0;
                }
              }
              goto code_r0x00018000858b;
            }
code_r0x0001800086ef:
            (*pcRam00000001808535b0)(uStack_e8);
          }
          (*pcRam00000001808536c8)(uStack_f8);
        }
        plVar10 = &lStack_a8;
        do {
          FUN_180008ce4(*plVar10);
          plVar10 = plVar10 + 1;
          lVar14 = lVar14 + -1;
        } while (lVar14 != 0);
      }
      else {
        iVar5 = 0x10;
      }
code_r0x000180008741:
      func_0x00018074608e(pbStack_b8);
      func_0x00018074608e(pbStack_c0);
      return iVar5;
    }
    func_0x00018074608e(pbVar6);
  }
  return 0xd;
}

