
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805af5c0(undefined8 param_1,int *param_2)

{
  longlong *plVar1;
  int *piVar2;
  ulonglong uVar3;
  ulonglong uVar4;
  longlong *plVar5;
  char cVar6;
  int iVar7;
  uint uVar8;
  undefined8 *puVar9;
  undefined8 uVar10;
  longlong *plVar11;
  longlong *plVar12;
  longlong *plVar13;
  ulonglong uVar14;
  undefined1 auStack_88 [32];
  undefined4 uStack_68;
  longlong lStack_60;
  longlong *plStack_58;
  undefined8 uStack_50;
  undefined8 uStack_48;
  undefined8 auStack_40 [3];
  ulonglong uStack_28;
  ulonglong uStack_20;
  
  uStack_48 = 0xfffffffffffffffe;
  uStack_20 = _DAT_1808559e0 ^ (ulonglong)auStack_88;
  uStack_50 = 0;
  plStack_58 = (longlong *)FUN_18058c5d0(param_1,0,0);
  if ((uRam000000018087957c & 1) == 0) {
    uRam000000018087957c = uRam000000018087957c | 1;
    FUN_1805d2e40();
    FUN_180745c88(&UNK_18075ec30);
  }
  FUN_1805dd720(0x180879580,&plStack_58);
  plVar13 = plStack_58;
  plVar12 = (longlong *)*plStack_58;
  do {
    if (plVar12 == plVar13) {
code_r0x0001805af7eb:
      plVar12 = (longlong *)*plVar13;
      *plVar13 = (longlong)plVar13;
      plVar13[1] = (longlong)plVar13;
      if (plVar12 != plVar13) {
        do {
          plVar11 = (longlong *)*plVar12;
          plVar5 = (longlong *)plVar12[3];
          if (plVar5 != (longlong *)0x0) {
            LOCK();
            plVar1 = plVar5 + 1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            plVar13 = plStack_58;
            if ((int)*plVar1 == 0) {
              (**(code **)*plVar5)(plVar5);
              LOCK();
              piVar2 = (int *)((longlong)plVar5 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              plVar13 = plStack_58;
              if (*piVar2 == 0) {
                (**(code **)(*plVar5 + 8))(plVar5);
                plVar13 = plStack_58;
              }
            }
          }
          __3_YAXPEAX_Z(plVar12);
          plVar12 = plVar11;
        } while (plVar11 != plVar13);
      }
      __3_YAXPEAX_Z(plVar13);
      FUN_180745b60(uStack_20 ^ (ulonglong)auStack_88);
      return;
    }
    iVar7 = (**(code **)(*(longlong *)plVar12[2] + 0xf0))();
    if (*param_2 == iVar7) {
      cVar6 = FUN_18057a5b0(4);
      if (cVar6 != '\0') {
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
        lStack_60 = CONCAT44(lStack_60._4_4_,*param_2);
        uStack_68 = 0x3db;
        FUN_18057a4b0(0x180879360,4,&UNK_1807cf290,&UNK_1807cf260);
      }
      goto code_r0x0001805af7eb;
    }
    puVar9 = (undefined8 *)
             (**(code **)(*(longlong *)plVar12[2] + 0x100))((longlong *)plVar12[2],auStack_40);
    plVar11 = (longlong *)(param_2 + 6);
    uVar3 = puVar9[2];
    if (0xf < (ulonglong)puVar9[3]) {
      puVar9 = (undefined8 *)*puVar9;
    }
    uVar4 = *(ulonglong *)(param_2 + 10);
    if (0xf < *(ulonglong *)(param_2 + 0xc)) {
      plVar11 = (longlong *)*plVar11;
    }
    uVar14 = uVar3;
    if (uVar4 < uVar3) {
      uVar14 = uVar4;
    }
    if (uVar14 == 0) {
      uVar8 = 0;
    }
    else {
      uVar8 = func_0x00018074660a(plVar11,puVar9);
    }
    if (uVar8 == 0) {
      if (uVar4 < uVar3) {
        uVar8 = 0xffffffff;
      }
      else {
        uVar8 = (uint)(uVar4 != uVar3);
      }
    }
    if (0xf < uStack_28) {
      __3_YAXPEAX_Z(auStack_40[0]);
    }
    if (uVar8 == 0) {
      cVar6 = FUN_18057a5b0(4);
      if (cVar6 != '\0') {
        plVar12 = (longlong *)(param_2 + 6);
        if (0xf < *(ulonglong *)(param_2 + 0xc)) {
          plVar12 = (longlong *)*plVar12;
        }
        uVar10 = FUN_18057a310();
        uStack_68 = 0x3e1;
        lStack_60 = (longlong)plVar12;
        FUN_18057a4b0(uVar10,4,&UNK_1807cf200,&UNK_1807cf260);
      }
      goto code_r0x0001805af7eb;
    }
    plVar12 = (longlong *)*plVar12;
  } while( true );
}

