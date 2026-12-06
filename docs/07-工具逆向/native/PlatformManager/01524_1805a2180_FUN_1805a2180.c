
/* WARNING: Type propagation algorithm not settling */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805a2180(longlong *******param_1)

{
  longlong *******ppppppplVar1;
  longlong *****ppppplVar2;
  longlong ****pppplVar3;
  longlong *****ppppplVar4;
  longlong ****pppplVar5;
  longlong *plVar6;
  code *pcVar7;
  longlong *plVar8;
  longlong ******pppppplVar9;
  ulonglong uVar10;
  undefined1 *puVar11;
  longlong lVar12;
  longlong ******pppppplVar13;
  longlong ******pppppplVar14;
  ulonglong uVar15;
  longlong ******pppppplVar16;
  undefined1 auStack_248 [32];
  longlong ******pppppplStack_228;
  longlong *****ppppplStack_220;
  longlong ******pppppplStack_218;
  longlong *****ppppplStack_210;
  ulonglong uStack_208;
  undefined1 auStack_200 [8];
  longlong *******ppppppplStack_1f8;
  longlong lStack_1f0;
  longlong *****appppplStack_1e8 [2];
  undefined1 auStack_1d8 [368];
  longlong *aplStack_68 [4];
  ulonglong uStack_48;
  
  lStack_1f0 = -2;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_248;
  ppppppplStack_1f8 = param_1;
  if ((longlong ******)0x1 < param_1[1]) {
    ppppplStack_210 = (longlong *****)0x0;
    pppppplVar9 = (longlong ******)FUN_1805a18b0(param_1,0,0);
    pppppplStack_228 = (longlong ******)FUN_18059eef0;
    pppppplStack_218 = pppppplVar9;
    FUN_180745ff0(appppplStack_1e8,0x10,0x1a,FUN_18059eec0);
    uVar10 = 0;
    uStack_208 = 0;
    pppppplVar16 = param_1[1];
    while (pppppplVar16 != (longlong ******)0x0) {
      ppppplVar2 = **param_1;
      pppplVar3 = *ppppplVar2;
      ppppplVar4 = *pppppplVar9;
      if (&pppppplStack_218 != param_1) {
        if (ppppplStack_210 == (longlong *****)0xaaaaaaaaaaaaaa9) {
          __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
          pcVar7 = (code *)swi(3);
          (*pcVar7)();
          return;
        }
        ppppplStack_210 = (longlong *****)((longlong)ppppplStack_210 + 1);
        param_1[1] = (longlong ******)((longlong)param_1[1] + -1);
      }
      *ppppplVar2[1] = (longlong ***)pppplVar3;
      *pppplVar3[1] = (longlong **)ppppplVar4;
      *ppppplVar4[1] = (longlong ***)ppppplVar2;
      pppplVar5 = ppppplVar4[1];
      ppppplVar4[1] = (longlong ****)pppplVar3[1];
      pppplVar3[1] = (longlong ***)ppppplVar2[1];
      ppppplVar2[1] = pppplVar5;
      uVar15 = 0;
      if (uVar10 == 0) {
code_r0x0001805a2424:
        pppppplVar16 = appppplStack_1e8 + uVar15 * 2;
        pppppplVar14 = pppppplVar9;
        if ((longlong *******)pppppplVar16 != &pppppplStack_218) {
          pppppplVar14 = (longlong ******)*pppppplVar16;
          *pppppplVar16 = (longlong *****)pppppplVar9;
          ppppplVar2 = *(longlong ******)(auStack_1d8 + uVar15 * 0x10 + -8);
          *(longlong ******)(auStack_1d8 + uVar15 * 0x10 + -8) = ppppplStack_210;
          pppppplStack_218 = pppppplVar14;
          ppppplStack_210 = ppppplVar2;
        }
        if (uVar15 == uVar10) {
          uStack_208 = uVar10 + 1;
          uVar10 = uStack_208;
        }
      }
      else {
        pppppplVar16 = appppplStack_1e8;
        do {
          if (pppppplVar16[1] == (longlong *****)0x0) break;
          if (&pppppplStack_218 != (longlong *******)pppppplVar16) {
            ppppplVar2 = *pppppplVar16;
            ppppplVar4 = (longlong *****)*ppppplVar2;
            pppppplVar14 = (longlong ******)*pppppplVar9;
            pppppplVar13 = pppppplVar9;
            while (ppppplVar4 != ppppplVar2) {
              uVar10 = uStack_208;
              pppppplVar13 = pppppplStack_218;
              if (pppppplVar14 == pppppplVar9) goto code_r0x0001805a2348;
              if (*(int *)(pppppplVar14 + 2) < *(int *)(ppppplVar4 + 2)) {
                pppppplVar14 = (longlong ******)*pppppplVar14;
                ppppplStack_220 = (longlong *****)0x1;
                pppppplStack_228 = pppppplVar14;
                FUN_1805a28a0(pppppplVar16,ppppplVar4,&pppppplStack_218);
                uVar10 = uStack_208;
                pppppplVar13 = pppppplStack_218;
              }
              else {
                ppppplVar4 = (longlong *****)*ppppplVar4;
              }
            }
            if (pppppplVar14 != pppppplVar9) {
              pppppplStack_228 = pppppplVar9;
              ppppplStack_220 = ppppplStack_210;
              FUN_1805a28a0(pppppplVar16,ppppplVar2,&pppppplStack_218);
              pppppplVar13 = pppppplStack_218;
            }
code_r0x0001805a2348:
            pppppplVar9 = (longlong ******)*pppppplVar16;
            *pppppplVar16 = (longlong *****)pppppplVar13;
            ppppplVar2 = pppppplVar16[1];
            pppppplVar16[1] = ppppplStack_210;
            pppppplStack_218 = pppppplVar9;
            ppppplStack_210 = ppppplVar2;
          }
          uVar15 = uVar15 + 1;
          pppppplVar16 = pppppplVar16 + 2;
        } while (uVar15 < uVar10);
        plVar8 = aplStack_68[0];
        param_1 = ppppppplStack_1f8;
        if (uVar15 != 0x19) goto code_r0x0001805a2424;
        plVar6 = (longlong *)*aplStack_68[0];
        pppppplVar16 = (longlong ******)*pppppplVar9;
        pppppplVar14 = pppppplVar9;
        while (ppppppplStack_1f8 = param_1, plVar6 != plVar8) {
          uVar10 = uStack_208;
          pppppplVar14 = pppppplStack_218;
          if (pppppplVar16 == pppppplVar9) goto code_r0x0001805a2471;
          if (*(int *)(pppppplVar16 + 2) < (int)plVar6[2]) {
            pppppplVar16 = (longlong ******)*pppppplVar16;
            ppppplStack_220 = (longlong *****)0x1;
            pppppplStack_228 = pppppplVar16;
            FUN_1805a28a0(aplStack_68,plVar6,&pppppplStack_218);
            uVar10 = uStack_208;
            pppppplVar14 = pppppplStack_218;
            param_1 = ppppppplStack_1f8;
          }
          else {
            plVar6 = (longlong *)*plVar6;
          }
        }
        if (pppppplVar16 != pppppplVar9) {
          pppppplStack_228 = pppppplVar9;
          ppppplStack_220 = ppppplStack_210;
          FUN_1805a28a0(aplStack_68,plVar8,&pppppplStack_218);
          param_1 = ppppppplStack_1f8;
          pppppplVar14 = pppppplStack_218;
        }
      }
code_r0x0001805a2471:
      pppppplVar9 = pppppplVar14;
      pppppplVar16 = param_1[1];
    }
    if (1 < uVar10) {
      puVar11 = auStack_1d8;
      lVar12 = uStack_208 - 1;
      do {
        if (puVar11 + -0x10 != puVar11) {
          FUN_1805a2b80(puVar11,puVar11 + -0x10,auStack_200);
        }
        puVar11 = puVar11 + 0x10;
        lVar12 = lVar12 + -1;
        uVar10 = uStack_208;
      } while (lVar12 != 0);
    }
    ppppppplVar1 = (longlong *******)(&ppppppplStack_1f8 + uVar10 * 2);
    if ((param_1 != ppppppplVar1) &&
       ((longlong *****)(&lStack_1f0)[uVar10 * 2] != (longlong *****)0x0)) {
      pppppplStack_228 = *ppppppplVar1;
      ppppplStack_220 = (longlong *****)(&lStack_1f0)[uVar10 * 2];
      FUN_1805a28a0(param_1,**param_1,ppppppplVar1,*pppppplStack_228);
    }
    FUN_180745f44(appppplStack_1e8,0x10,0x1a,FUN_18059eef0);
    pppppplVar16 = (longlong ******)*pppppplVar9;
    *pppppplVar9 = (longlong *****)pppppplVar9;
    pppppplVar9[1] = (longlong *****)pppppplVar9;
    while (pppppplVar16 != pppppplVar9) {
      pppppplVar16 = (longlong ******)*pppppplVar16;
      __3_YAXPEAX_Z();
    }
    __3_YAXPEAX_Z(pppppplVar9);
  }
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_248);
  return;
}

