
undefined8 FUN_1806b33f0(undefined8 param_1,longlong param_2)

{
  longlong *plVar1;
  int *piVar2;
  undefined4 uVar3;
  longlong lVar4;
  char cVar5;
  int iVar6;
  undefined8 uVar7;
  longlong *plVar8;
  longlong *plVar9;
  undefined8 uVar10;
  undefined8 uStack_20;
  longlong *plStack_18;
  
  uVar10 = 0xfffffffffffffffe;
  plVar9 = (longlong *)0x0;
  if (*(longlong *)(param_2 + 0x28) != 0) {
    plVar9 = (longlong *)(*(longlong *)(param_2 + 0x28) + 8);
  }
  while( true ) {
    plVar8 = (longlong *)(*(longlong *)(param_2 + 0x28) + 8);
    if (*(longlong *)(param_2 + 0x28) == 0) {
      plVar8 = (longlong *)0x0;
    }
    if (plVar9 == plVar8 + *(int *)(param_2 + 0x20)) break;
    lVar4 = *plVar9;
    if ((*(uint *)(lVar4 + 0x10) >> 2 & 1) == 0) {
      cVar5 = FUN_18057a5b0(3);
      if (cVar5 != '\0') {
        uVar3 = *(undefined4 *)(*plVar9 + 0x18);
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
        FUN_18057a4b0(0x180879360,3,&UNK_1807ed3b0,&UNK_1807ed3d8,0x319,uVar3,uVar10);
      }
    }
    else {
      uStack_20 = 0;
      plStack_18 = (longlong *)0x0;
      iVar6 = FUN_1806b0ec0(lVar4,*(undefined4 *)(lVar4 + 0x18),&uStack_20);
      if (iVar6 == 0) {
        lVar4 = *plVar9;
        *(uint *)(lVar4 + 0x10) = *(uint *)(lVar4 + 0x10) & 0xfffffffb;
        uVar7 = *(undefined8 *)(lVar4 + 0x20);
        *(undefined8 *)(lVar4 + 0x20) = 0;
        FUN_1806b7120(uStack_20,uVar7);
      }
      else {
        cVar5 = FUN_18057a5b0(4);
        if (cVar5 != '\0') {
          uVar3 = *(undefined4 *)(*plVar9 + 0x18);
          uVar7 = FUN_18057a310();
          FUN_18057a4b0(uVar7,4,&UNK_1807ed388,&UNK_1807ed3d8,0x321,uVar3);
        }
      }
      plVar8 = plStack_18;
      if (plStack_18 != (longlong *)0x0) {
        LOCK();
        plVar1 = plStack_18 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plStack_18)(plStack_18);
          LOCK();
          piVar2 = (int *)((longlong)plVar8 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plStack_18 + 8))();
          }
        }
      }
    }
    plVar9 = plVar9 + 1;
  }
  return 0;
}

