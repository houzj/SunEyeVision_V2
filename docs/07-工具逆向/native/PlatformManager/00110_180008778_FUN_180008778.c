
ulonglong FUN_180008778(undefined8 param_1,undefined8 *param_2,undefined8 *param_3,
                       undefined8 param_4,int param_5)

{
  undefined8 *puVar1;
  uint uVar2;
  int iVar3;
  ulonglong uVar4;
  longlong lVar5;
  undefined8 *puVar6;
  ulonglong uVar7;
  ulonglong uVar8;
  ulonglong uVar9;
  int iVar10;
  longlong *plVar11;
  ulonglong uVar12;
  int iVar13;
  uint uVar14;
  longlong alStack_a8 [2];
  uint uStack_98;
  uint uStack_94;
  int iStack_90;
  longlong lStack_88;
  uint uStack_80;
  longlong lStack_78;
  int iStack_70;
  longlong alStack_68 [8];
  ulonglong uVar15;
  
  uVar4 = (*pcRam00000001808536b0)(param_4,&lStack_88);
  uVar7 = 0;
  if ((int)uVar4 != 0) {
    return uVar4;
  }
  uVar2 = (*pcRam00000001808535a0)(&lStack_78);
  if (uVar2 != 0) {
    (*pcRam00000001808536c8)(lStack_88);
    return (ulonglong)uVar2;
  }
  uVar2 = (*pcRam00000001808536b8)(lStack_78,param_4);
  uVar9 = (ulonglong)uVar2;
  uVar4 = uVar7;
  uVar8 = uVar7;
  if (uVar2 != 0) {
code_r0x000180008c5e:
    (*pcRam00000001808536c8)(lStack_88);
    (*pcRam00000001808535b0)(lStack_78);
    return uVar9;
  }
  do {
    lVar5 = FUN_180008c98();
    alStack_68[uVar8] = lVar5;
    if (lVar5 == 0) {
      if (0 < (longlong)uVar8) {
        do {
          FUN_180008ce4(alStack_68[uVar7]);
          uVar7 = uVar7 + 1;
        } while ((longlong)uVar7 < (longlong)uVar8);
      }
      uVar9 = 0xd;
      goto code_r0x000180008c5e;
    }
    uVar2 = (int)uVar4 + 1;
    uVar4 = (ulonglong)uVar2;
    uVar8 = uVar8 + 1;
  } while ((int)uVar2 < 8);
  puVar6 = (undefined8 *)FUN_180008c98();
  if (puVar6 == (undefined8 *)0x0) {
    uVar4 = 0xd;
  }
  else {
    iVar3 = (*pcRam00000001808535f0)(lStack_78,1);
    if (iVar3 == 0) {
      uVar2 = (*pcRam00000001808535c0)(*param_2,*puVar6);
      uVar4 = (ulonglong)uVar2;
      if (uVar2 != 0) goto code_r0x000180008c0c;
      uVar2 = (*pcRam00000001808535c0)(param_2[1],puVar6[1]);
      uVar4 = (ulonglong)uVar2;
      if (uVar2 != 0) goto code_r0x000180008c0c;
      uVar2 = (*pcRam00000001808535c0)(param_2[2],puVar6[2]);
    }
    else {
      uVar2 = (*pcRam0000000180853698)(*param_2,lStack_78,param_4,*puVar6);
      uVar4 = (ulonglong)uVar2;
      if (uVar2 != 0) goto code_r0x000180008c0c;
      uVar2 = (*pcRam0000000180853698)(param_2[1],lStack_78,param_4,puVar6[1]);
      uVar4 = (ulonglong)uVar2;
      if (uVar2 != 0) goto code_r0x000180008c0c;
      uVar2 = (*pcRam0000000180853698)(param_2[2],lStack_78,param_4,puVar6[2]);
    }
    uVar4 = (ulonglong)uVar2;
    if (uVar2 == 0) {
      (*pcRam00000001808535b0)(lStack_78);
      lStack_78 = 0;
      uVar2 = FUN_180009530(puVar6,alStack_68[0],param_4,lStack_88);
      uVar4 = (ulonglong)uVar2;
      if (uVar2 == 0) {
        uVar2 = FUN_180009530(alStack_68[0],alStack_68[0],param_4,lStack_88);
        uVar4 = (ulonglong)uVar2;
        if (uVar2 == 0) {
          uVar2 = FUN_180009530(alStack_68[0],alStack_68[0],param_4,lStack_88);
          uVar4 = (ulonglong)uVar2;
          if (uVar2 == 0) {
            lVar5 = 9;
            plVar11 = alStack_68;
            do {
              alStack_a8[0] = lStack_88;
              uVar2 = FUN_180008d14(*plVar11,puVar6,plVar11[1],param_4);
              uVar4 = (ulonglong)uVar2;
              if (uVar2 != 0) goto code_r0x000180008c0c;
              lVar5 = lVar5 + 1;
              plVar11 = plVar11 + 1;
            } while (lVar5 < 0x10);
            iVar3 = (*pcRam00000001808535e0)(param_1);
            uVar4 = 1;
            uStack_98 = 0;
            iStack_90 = 1;
            uStack_94 = 1;
            iStack_70 = iVar3 + -1;
            uVar8 = uVar7;
            uVar9 = uVar7;
            uVar12 = uVar7;
            uVar15 = uVar7;
            iVar3 = iVar3 + -1;
code_r0x0001800089a8:
            do {
              uVar2 = (uint)uVar9;
              iStack_90 = iStack_90 + -1;
              iVar10 = (int)uVar12;
              iVar13 = (int)uVar15;
              if (iStack_90 == 0) {
                if (iVar3 == -1) {
                  if ((iVar10 != 2) || (uVar9 = uVar7, iVar13 < 1)) goto code_r0x000180008bf2;
                  goto code_r0x000180008b40;
                }
                uVar2 = (*pcRam00000001808535d8)(param_1,iVar3);
                uVar4 = (ulonglong)uStack_94;
                uVar8 = (ulonglong)uStack_98;
                iVar3 = iVar3 + -1;
                iStack_90 = iRam0000000180853598;
                iStack_70 = iVar3;
              }
              uVar9 = (ulonglong)(uVar2 * 2);
              uStack_80 = uVar2 * 2;
              uVar2 = uVar2 >> ((char)iRam0000000180853598 - 1U & 0x1f) & 1;
            } while ((iVar10 == 0) && (uVar2 == 0));
            if ((iVar10 == 1) && (uVar2 == 0)) {
              uVar2 = FUN_180009530(param_3,param_3,param_4,lStack_88);
              uVar4 = (ulonglong)uVar2;
              if (uVar2 != 0) goto code_r0x000180008c0c;
              uVar4 = (ulonglong)uStack_94;
              uVar8 = (ulonglong)uStack_98;
            }
            else {
              uVar14 = iVar13 + 1;
              uVar15 = (ulonglong)uVar14;
              uVar12 = 2;
              uStack_98 = (uint)uVar8 | uVar2 << (4U - (char)uVar14 & 0x1f);
              uVar8 = (ulonglong)uStack_98;
              if (uVar14 != 4) goto code_r0x0001800089a8;
              uVar8 = uVar7;
              if ((int)uVar4 == 1) {
                puVar1 = (undefined8 *)alStack_a8[(int)uStack_98];
                uVar2 = (*pcRam00000001808535c0)(*puVar1,*param_3);
                uVar4 = (ulonglong)uVar2;
                if (uVar2 != 0) goto code_r0x000180008c0c;
                uVar2 = (*pcRam00000001808535c0)(puVar1[1],param_3[1]);
                uVar4 = (ulonglong)uVar2;
                if (uVar2 != 0) goto code_r0x000180008c0c;
                uVar2 = (*pcRam00000001808535c0)(puVar1[2],param_3[2]);
                uVar4 = (ulonglong)uVar2;
                if (uVar2 != 0) goto code_r0x000180008c0c;
                uStack_94 = 0;
                uVar4 = uVar7;
              }
              else {
                do {
                  uVar2 = FUN_180009530(param_3,param_3,param_4,lStack_88);
                  uVar4 = (ulonglong)uVar2;
                  if (uVar2 != 0) goto code_r0x000180008c0c;
                  uVar2 = (int)uVar8 + 1;
                  uVar8 = (ulonglong)uVar2;
                } while ((int)uVar2 < 4);
                alStack_a8[0] = lStack_88;
                uVar2 = FUN_180008d14(param_3,alStack_a8[(int)uStack_98],param_3,param_4);
                uVar4 = (ulonglong)uVar2;
                if (uVar2 != 0) goto code_r0x000180008c0c;
                uVar4 = (ulonglong)uStack_94;
              }
              uStack_98 = 0;
              uVar12 = 1;
              uVar8 = uVar7;
              uVar15 = uVar7;
            }
            uVar9 = (ulonglong)uStack_80;
            iVar3 = iStack_70;
            goto code_r0x0001800089a8;
          }
        }
      }
    }
  }
  goto code_r0x000180008c0c;
  while( true ) {
    uVar8 = (ulonglong)uStack_98;
    uVar2 = (int)uVar9 + 1;
    uVar9 = (ulonglong)uVar2;
    if (iVar13 <= (int)uVar2) break;
code_r0x000180008b40:
    uVar2 = (uint)uVar8;
    if ((int)uVar4 == 0) {
      uVar2 = FUN_180009530(param_3,param_3,param_4,lStack_88);
      uVar4 = (ulonglong)uVar2;
      if (uVar2 != 0) goto code_r0x000180008c0c;
      uVar4 = (ulonglong)uStack_94;
      uVar2 = uStack_98;
    }
    uStack_98 = uVar2 * 2;
    if ((uStack_98 & 0x10) != 0) {
      if ((int)uVar4 == 1) {
        uVar2 = (*pcRam00000001808535c0)(*puVar6,*param_3);
        uVar4 = (ulonglong)uVar2;
        if (uVar2 != 0) goto code_r0x000180008c0c;
        uVar2 = (*pcRam00000001808535c0)(puVar6[1],param_3[1]);
        uVar4 = (ulonglong)uVar2;
        if (uVar2 != 0) goto code_r0x000180008c0c;
        uVar2 = (*pcRam00000001808535c0)(puVar6[2],param_3[2]);
        uVar4 = (ulonglong)uVar2;
        if (uVar2 != 0) goto code_r0x000180008c0c;
        uStack_94 = 0;
        uVar4 = uVar7;
      }
      else {
        alStack_a8[0] = lStack_88;
        uVar2 = FUN_180008d14(param_3,puVar6,param_3,param_4);
        uVar4 = (ulonglong)uVar2;
        if (uVar2 != 0) goto code_r0x000180008c0c;
        uVar4 = (ulonglong)uStack_94;
      }
    }
  }
code_r0x000180008bf2:
  if (param_5 == 0) {
    uVar4 = 0;
  }
  else {
    uVar2 = FUN_180008100(param_3,param_4,lStack_88);
    uVar4 = (ulonglong)uVar2;
  }
code_r0x000180008c0c:
  if (lStack_78 != 0) {
    (*pcRam00000001808535b0)();
  }
  (*pcRam00000001808536c8)(lStack_88);
  FUN_180008ce4(puVar6);
  do {
    FUN_180008ce4(alStack_68[uVar7]);
    uVar7 = uVar7 + 1;
  } while ((longlong)uVar7 < 8);
  return uVar4;
}

