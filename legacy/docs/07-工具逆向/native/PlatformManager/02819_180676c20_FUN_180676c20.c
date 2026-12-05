
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180676c20(undefined8 param_1,longlong param_2,int param_3,undefined8 param_4)

{
  ulonglong uVar1;
  longlong lVar2;
  char cVar3;
  int *piVar4;
  uint *puVar5;
  undefined8 uVar6;
  longlong *plVar7;
  longlong lVar8;
  undefined4 *puVar9;
  char *pcVar10;
  ulonglong uVar11;
  longlong lVar12;
  undefined1 auStack_188 [32];
  undefined4 uStack_168;
  longlong lStack_160;
  uint *puStack_158;
  longlong lStack_150;
  longlong lStack_148;
  undefined8 uStack_138;
  undefined8 uStack_130;
  undefined8 uStack_128;
  undefined8 uStack_120;
  undefined8 uStack_118;
  undefined8 uStack_110;
  undefined4 uStack_108;
  undefined8 uStack_100;
  undefined4 uStack_f8;
  undefined8 uStack_e8;
  undefined1 auStack_e0 [24];
  uint uStack_c8;
  uint uStack_c4;
  uint uStack_c0;
  uint uStack_bc;
  longlong *plStack_b0;
  undefined8 uStack_a8;
  undefined8 uStack_a0;
  undefined8 uStack_98;
  uint *puStack_90;
  int iStack_78;
  int iStack_74;
  int iStack_70;
  int iStack_6c;
  char acStack_68 [32];
  ulonglong uStack_48;
  
  uStack_e8 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_188;
  if (param_2 == 0) goto code_r0x00018067709b;
  FUN_1805fb460(&uStack_c8);
  uStack_138 = uStack_a8;
  lVar12 = 0;
  uStack_130 = 0;
  uStack_128 = 0;
  uStack_120 = 0;
  uStack_118 = 0;
  uStack_110 = 0x100;
  uStack_108 = 0;
  uStack_100 = 0;
  uStack_f8 = 2;
  puStack_158 = &uStack_c8;
  lStack_150 = param_2;
  lStack_148 = param_2;
  piVar4 = (int *)FUN_180600f10(&uStack_138,auStack_e0,&lStack_150,&uStack_c8);
  iStack_78 = *piVar4;
  iStack_74 = piVar4[1];
  iStack_70 = piVar4[2];
  iStack_6c = piVar4[3];
  puVar5 = puStack_90;
  if ((iStack_78 == 0) && (puVar5 = puStack_90 + -4, &uStack_c8 != puVar5)) {
    uStack_c8 = *puVar5;
    uStack_c4 = puStack_90[-3];
    uStack_c0 = puStack_90[-2];
    uStack_bc = puStack_90[-1];
    *(undefined2 *)((longlong)puStack_90 + -2) = 0;
  }
  puStack_90 = puVar5;
  FUN_1805fbf70(&uStack_c8);
  free(uStack_128);
  __3_YAXPEAX_Z(uStack_130);
  if (iStack_78 == 0) {
    uVar11 = (ulonglong)uStack_c8;
    uVar1 = CONCAT44(uStack_bc,uStack_c0);
    plVar7 = (longlong *)FUN_1805fb710(&uStack_c8,&puStack_158);
    if (*plVar7 == uVar11 * 0x20 + (uVar1 & 0xffffffffffff)) {
      cVar3 = FUN_18057a5b0(4);
      if (cVar3 != '\0') {
        uVar6 = FUN_18057a310();
        uStack_168 = 0x5ea;
        FUN_18057a4b0(uVar6,4,&UNK_1807e7550,&UNK_1807e7ec0);
      }
    }
    else {
      uVar6 = FUN_1805fb9b0(&uStack_c8,&UNK_1807dd648);
      lVar8 = FUN_1805fb9b0(uVar6,&UNK_1807e73d0);
      if ((((*(byte *)(lVar8 + 0xe) >> 5 & 1) == 0) ||
          (lVar8 = FUN_1805fb9b0(uVar6,&UNK_1807e7fd8), (*(ushort *)(lVar8 + 0xe) >> 10 & 1) == 0))
         || (lVar8 = FUN_1805fb9b0(uVar6,&UNK_1807e73f0), (*(ushort *)(lVar8 + 0xe) >> 10 & 1) == 0)
         ) {
        cVar3 = FUN_18057a5b0(4);
        if (cVar3 != '\0') {
          uVar6 = FUN_18057a310();
          uStack_168 = 0x5f3;
          lStack_160 = param_2;
          FUN_18057a4b0(uVar6,4,&UNK_1807e7138,&UNK_1807e7ec0);
        }
      }
      else {
        acStack_68[0] = '\0';
        acStack_68[1] = '\0';
        acStack_68[2] = '\0';
        acStack_68[3] = '\0';
        acStack_68[4] = '\0';
        acStack_68[5] = '\0';
        acStack_68[6] = '\0';
        acStack_68[7] = '\0';
        acStack_68[8] = '\0';
        acStack_68[9] = '\0';
        acStack_68[10] = '\0';
        acStack_68[0xb] = '\0';
        acStack_68[0xc] = '\0';
        acStack_68[0xd] = '\0';
        acStack_68[0xe] = '\0';
        acStack_68[0xf] = '\0';
        acStack_68[0x10] = '\0';
        acStack_68[0x11] = '\0';
        acStack_68[0x12] = '\0';
        acStack_68[0x13] = '\0';
        acStack_68[0x14] = '\0';
        acStack_68[0x15] = '\0';
        acStack_68[0x16] = '\0';
        acStack_68[0x17] = '\0';
        acStack_68[0x18] = '\0';
        acStack_68[0x19] = '\0';
        acStack_68[0x1a] = '\0';
        acStack_68[0x1b] = '\0';
        acStack_68[0x1c] = '\0';
        acStack_68[0x1d] = '\0';
        acStack_68[0x1e] = '\0';
        acStack_68[0x1f] = 0;
        if (param_3 == 1) {
          puVar9 = (undefined4 *)FUN_1805fb9b0(uVar6,&UNK_1807e73d0);
          _snprintf(acStack_68,0x1f,&UNK_1807c90b0,*puVar9);
          if (acStack_68[0] != '\0') {
            lVar8 = -1;
            do {
              lVar12 = lVar8 + 1;
              lVar2 = lVar8 + 1;
              lVar8 = lVar12;
            } while (acStack_68[lVar2] != '\0');
          }
code_r0x000180676f9a:
          pcVar10 = acStack_68;
        }
        else if (param_3 == 2) {
          pcVar10 = (char *)FUN_1805fb9b0(uVar6,&UNK_1807e7fd8);
          if ((*(ushort *)(pcVar10 + 0xe) & 0x1000) == 0) {
            pcVar10 = (char *)(*(ulonglong *)(pcVar10 + 8) & 0xffffffffffff);
          }
          if (*pcVar10 != '\0') {
            lVar12 = -1;
            do {
              lVar12 = lVar12 + 1;
            } while (pcVar10[lVar12] != '\0');
          }
        }
        else {
          if (param_3 != 4) {
            if (param_3 != 8) {
              cVar3 = FUN_18057a5b0(4);
              if (cVar3 != '\0') {
                uVar6 = FUN_18057a310();
                lStack_160 = CONCAT44(lStack_160._4_4_,param_3);
                uStack_168 = 0x60c;
                FUN_18057a4b0(uVar6,4,&UNK_1807e7fe8,&UNK_1807e7ec0);
              }
              goto code_r0x00018067702f;
            }
            puVar9 = (undefined4 *)FUN_1805fb9b0(uVar6,&UNK_1807e7400);
            _snprintf(acStack_68,0x1f,&UNK_1807c90b0,*puVar9);
            if (acStack_68[0] != '\0') {
              lVar8 = -1;
              do {
                lVar12 = lVar8 + 1;
                lVar2 = lVar8 + 1;
                lVar8 = lVar12;
              } while (acStack_68[lVar2] != '\0');
            }
            goto code_r0x000180676f9a;
          }
          pcVar10 = (char *)FUN_1805fb9b0(uVar6,&UNK_1807e73f0);
          if ((*(ushort *)(pcVar10 + 0xe) & 0x1000) == 0) {
            pcVar10 = (char *)(*(ulonglong *)(pcVar10 + 8) & 0xffffffffffff);
          }
          if (*pcVar10 != '\0') {
            lVar12 = -1;
            do {
              lVar12 = lVar12 + 1;
            } while (pcVar10[lVar12] != '\0');
          }
        }
        FUN_180577de0(param_4,pcVar10,lVar12);
      }
    }
  }
  else {
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 != '\0') {
      uVar6 = FUN_18057a310();
      uStack_168 = 0x5e4;
      FUN_18057a4b0(uVar6,4,&UNK_1807e7538,&UNK_1807e7ec0);
    }
  }
code_r0x00018067702f:
  if (plStack_b0 != (longlong *)0x0) {
    if (*plStack_b0 == 0) {
code_r0x000180677060:
      lVar12 = *plStack_b0;
      if ((lVar12 != 0) && (lVar12 == plStack_b0[2])) {
        *(undefined8 *)(lVar12 + 8) = 0;
      }
    }
    else {
      do {
        if (*plStack_b0 == plStack_b0[2]) goto code_r0x000180677060;
        lVar12 = *(longlong *)(*plStack_b0 + 0x10);
        free(*plStack_b0);
        *plStack_b0 = lVar12;
      } while (lVar12 != 0);
    }
    __3_YAXPEAX_Z(plStack_b0[4]);
    __3_YAXPEAX_Z(plStack_b0);
  }
  free(uStack_98);
  __3_YAXPEAX_Z(uStack_a0);
code_r0x00018067709b:
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_188);
  return;
}

