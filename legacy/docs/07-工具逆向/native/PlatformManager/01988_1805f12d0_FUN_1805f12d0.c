
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805f12d0(undefined8 param_1,int param_2,int param_3,undefined8 param_4)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  longlong lVar4;
  char cVar5;
  undefined4 uVar6;
  longlong *plVar7;
  undefined8 uVar8;
  longlong *plVar9;
  undefined *puVar10;
  longlong *plVar11;
  longlong lVar12;
  longlong lVar13;
  longlong lVar14;
  undefined1 auStack_1a8 [32];
  undefined4 uStack_188;
  int iStack_180;
  longlong *plStack_178;
  undefined8 uStack_170;
  longlong *plStack_168;
  longlong lStack_160;
  undefined8 uStack_158;
  char acStack_148 [256];
  ulonglong uStack_48;
  
  uStack_158 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_1a8;
  lVar14 = 0;
  lStack_160 = 0;
  plVar7 = (longlong *)FUN_18058c5d0(param_1,0,0);
  plStack_168 = plVar7;
  if (param_2 == 1) {
    FUN_1805f0da0(param_1,param_3,&plStack_168);
  }
  else {
    if (param_2 != 0x14) {
      cVar5 = FUN_18057a5b0(4);
      if (cVar5 != '\0') {
        uVar8 = FUN_18057a310();
        uStack_188 = 0x21cb;
        iStack_180 = param_2;
        FUN_18057a4b0(uVar8,4,&UNK_1807db350,&UNK_1807db3d0);
      }
      goto code_r0x0001805f1672;
    }
    FUN_1805f0ef0(param_1,param_3,&plStack_168);
  }
  acStack_148[0] = '\0';
  func_0x000180746610(acStack_148 + 1,0,0xff);
  _snprintf(acStack_148,0xff);
  lVar13 = lVar14;
  if (acStack_148[0] != '\0') {
    lVar12 = -1;
    do {
      lVar4 = lVar12 + 1;
      lVar13 = lVar12 + 1;
      lVar12 = lVar12 + 1;
    } while (acStack_148[lVar4] != '\0');
  }
  FUN_180577de0(param_4,acStack_148,lVar13);
  plVar7 = plStack_168;
  if (lStack_160 == 0) {
    cVar5 = FUN_18057a5b0(2);
    plVar7 = plStack_168;
    if (cVar5 != '\0') {
      uVar8 = FUN_18057a310();
      uStack_188 = 0x21d5;
      iStack_180 = param_3;
      FUN_18057a4b0(uVar8,2,&UNK_1807db410,&UNK_1807db3d0);
      plVar7 = plStack_168;
    }
  }
  else {
    for (plVar11 = (longlong *)*plStack_168; plVar11 != plVar7; plVar11 = (longlong *)*plVar11) {
      if (plVar11 != (longlong *)*plVar7) {
        FUN_180581e20(param_4,&UNK_1807db3cc,1);
      }
      uVar6 = (**(code **)(*(longlong *)plVar11[2] + 0x58))();
      _snprintf(acStack_148,0xff,&UNK_1807db46c,uVar6);
      lVar13 = lVar14;
      if (acStack_148[0] != '\0') {
        lVar12 = -1;
        do {
          lVar4 = lVar12 + 1;
          lVar13 = lVar12 + 1;
          lVar12 = lVar12 + 1;
        } while (acStack_148[lVar4] != '\0');
      }
      FUN_180581e20(param_4,acStack_148,lVar13);
      plStack_178 = (longlong *)0x0;
      uStack_170 = 0;
      plStack_178 = (longlong *)FUN_1805a18b0();
      (**(code **)(*(longlong *)plVar11[2] + 0xe0))((longlong *)plVar11[2],&plStack_178);
      plVar9 = (longlong *)*plStack_178;
      if (plVar9 != plStack_178) {
        do {
          if (plVar9 != (longlong *)*plStack_178) {
            FUN_180581e20(param_4,&UNK_1807db468,1);
          }
          _snprintf(acStack_148,0xff,&UNK_1807c90b0,(int)plVar9[2]);
          lVar13 = lVar14;
          if (acStack_148[0] != '\0') {
            lVar12 = -1;
            do {
              lVar4 = lVar12 + 1;
              lVar13 = lVar12 + 1;
              lVar12 = lVar12 + 1;
            } while (acStack_148[lVar4] != '\0');
          }
          FUN_180581e20(param_4,acStack_148,lVar13);
          plVar9 = (longlong *)*plVar9;
        } while (plVar9 != plStack_178);
      }
      plVar9 = (longlong *)*plStack_178;
      *plStack_178 = (longlong)plStack_178;
      plStack_178[1] = (longlong)plStack_178;
      uStack_170 = 0;
      if (plVar9 != plStack_178) {
        do {
          plVar9 = (longlong *)*plVar9;
          __3_YAXPEAX_Z();
        } while (plVar9 != plStack_178);
      }
      (**(code **)(*(longlong *)plVar11[2] + 0xd8))((longlong *)plVar11[2],&plStack_178);
      plVar9 = (longlong *)*plStack_178;
      if (plVar9 != plStack_178) {
        do {
          puVar10 = &UNK_1807cfcb0;
          if (plVar9 != (longlong *)*plStack_178) {
            puVar10 = &UNK_1807db468;
          }
          FUN_180581e20(param_4,puVar10,1);
          _snprintf(acStack_148,0xff,&UNK_1807c90b0,(int)plVar9[2]);
          lVar13 = lVar14;
          if (acStack_148[0] != '\0') {
            lVar12 = -1;
            do {
              lVar4 = lVar12 + 1;
              lVar13 = lVar12 + 1;
              lVar12 = lVar12 + 1;
            } while (acStack_148[lVar4] != '\0');
          }
          FUN_180581e20(param_4,acStack_148,lVar13);
          plVar9 = (longlong *)*plVar9;
        } while (plVar9 != plStack_178);
      }
      plVar9 = (longlong *)*plStack_178;
      *plStack_178 = (longlong)plStack_178;
      plStack_178[1] = (longlong)plStack_178;
      uStack_170 = 0;
      if (plVar9 != plStack_178) {
        do {
          plVar9 = (longlong *)*plVar9;
          __3_YAXPEAX_Z();
        } while (plVar9 != plStack_178);
      }
      __3_YAXPEAX_Z(plStack_178);
    }
  }
code_r0x0001805f1672:
  plVar11 = (longlong *)*plVar7;
  *plVar7 = (longlong)plVar7;
  plVar7[1] = (longlong)plVar7;
  if (plVar11 != plVar7) {
    do {
      plVar9 = (longlong *)*plVar11;
      plVar3 = (longlong *)plVar11[3];
      if (plVar3 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar3 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        plVar7 = plStack_168;
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar3)(plVar3);
          LOCK();
          piVar2 = (int *)((longlong)plVar3 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          plVar7 = plStack_168;
          if (*piVar2 == 0) {
            (**(code **)(*plVar3 + 8))(plVar3);
            plVar7 = plStack_168;
          }
        }
      }
      __3_YAXPEAX_Z(plVar11);
      plVar11 = plVar9;
    } while (plVar9 != plVar7);
  }
  __3_YAXPEAX_Z(plVar7);
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_1a8);
  return;
}

