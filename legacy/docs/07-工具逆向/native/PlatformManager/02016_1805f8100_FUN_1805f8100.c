
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805f8100(longlong param_1)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  longlong *plVar4;
  char cVar5;
  undefined8 *puVar6;
  longlong *plVar7;
  longlong *plVar8;
  undefined1 auStack_98 [32];
  undefined4 uStack_78;
  undefined4 uStack_70;
  undefined8 *puStack_68;
  longlong *plStack_58;
  undefined8 uStack_50;
  undefined8 uStack_48;
  undefined8 auStack_40 [3];
  ulonglong uStack_28;
  ulonglong uStack_20;
  
  uStack_48 = 0xfffffffffffffffe;
  uStack_20 = _DAT_1808559e0 ^ (ulonglong)auStack_98;
  uStack_50 = 0;
  plStack_58 = (longlong *)FUN_18058c5d0(param_1,0,0);
  FUN_18069b0f0(param_1 + 0x7d490,&plStack_58);
  plVar8 = plStack_58;
  plVar7 = (longlong *)*plStack_58;
  do {
    if (plVar7 == plStack_58) {
code_r0x0001805f8267:
      plVar7 = (longlong *)*plVar8;
      *plVar8 = (longlong)plVar8;
      plVar8[1] = (longlong)plVar8;
      if (plVar7 != plVar8) {
        do {
          plVar3 = (longlong *)*plVar7;
          plVar4 = (longlong *)plVar7[3];
          if (plVar4 != (longlong *)0x0) {
            LOCK();
            plVar1 = plVar4 + 1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            plVar8 = plStack_58;
            if ((int)*plVar1 == 0) {
              (**(code **)*plVar4)(plVar4);
              LOCK();
              piVar2 = (int *)((longlong)plVar4 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              plVar8 = plStack_58;
              if (*piVar2 == 0) {
                (**(code **)(*plVar4 + 8))(plVar4);
                plVar8 = plStack_58;
              }
            }
          }
          __3_YAXPEAX_Z(plVar7);
          plVar7 = plVar3;
        } while (plVar3 != plVar8);
      }
      __3_YAXPEAX_Z(plVar8);
      FUN_180745b60(uStack_20 ^ (ulonglong)auStack_98);
      return;
    }
    if (*(char *)(plVar7[2] + 0x210) == '\0') {
      cVar5 = FUN_18057a5b0(2);
      if (cVar5 != '\0') {
        plVar7 = (longlong *)plVar7[2];
        puVar6 = (undefined8 *)(**(code **)(*plVar7 + 0x100))(plVar7,auStack_40);
        if (0xf < (ulonglong)puVar6[3]) {
          puVar6 = (undefined8 *)*puVar6;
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
        uStack_70 = (**(code **)(*plVar7 + 0x58))(plVar7);
        uStack_78 = 0x2644;
        puStack_68 = puVar6;
        FUN_18057a4b0(0x180879360,2,&UNK_1807dbf60,&UNK_1807dc040);
        if (0xf < uStack_28) {
          __3_YAXPEAX_Z(auStack_40[0]);
        }
      }
      goto code_r0x0001805f8267;
    }
    plVar7 = (longlong *)*plVar7;
  } while( true );
}

