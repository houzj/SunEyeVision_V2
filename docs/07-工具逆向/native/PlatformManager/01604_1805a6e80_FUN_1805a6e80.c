
undefined8 FUN_1805a6e80(void)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  undefined8 in_R9;
  undefined4 uVar4;
  undefined8 uVar5;
  
  uVar5 = 0xfffffffffffffffe;
  puRam0000000180879460 = &UNK_1807cdc80;
  uRam0000000180879468 = 1;
  uRam0000000180879470 = 0;
  uRam0000000180879478 = 0;
  uRam0000000180879480 = 0;
  plRam0000000180879488 = (longlong *)0x0;
  uRam0000000180879490 = 0;
  plRam0000000180879498 = (longlong *)0x0;
  uRam00000001808794a0 = 0;
  plRam00000001808794a8 = (longlong *)0x0;
  uRam00000001808794b0 = 0;
  uRam00000001808794b8 = 0;
  uRam00000001808794c0 = 0;
  uRam00000001808794c8 = 0;
  uRam00000001808794d0 = 0;
  uRam00000001808794d8 = 0;
  uRam00000001808794e0 = 0;
  uVar4 = InitializeCriticalSection(0x1808794e8);
  uRam0000000180879510 = 0;
  uRam0000000180879518 = 0;
  uRam0000000180879510 = FUN_180596c10(uVar4,0,0,in_R9,uVar5);
  uVar4 = InitializeCriticalSection(0x180879520);
  uRam0000000180879548 = 0;
  uRam0000000180879550 = 0;
  uRam0000000180879548 = FUN_180596c10(uVar4,0,0);
  plVar3 = plRam0000000180879488;
  uRam0000000180879558 = 0x101;
  uRam000000018087955a = 0;
  uRam000000018087955c = 5;
  uRam0000000180879560 = 0;
  uRam0000000180879568 = 0;
  uRam0000000180879570 = 0;
  plRam0000000180879488 = (longlong *)0x0;
  uRam0000000180879480 = 0;
  if (plVar3 != (longlong *)0x0) {
    LOCK();
    plVar1 = plVar3 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 == 0) {
      (**(code **)*plVar3)(plVar3);
      LOCK();
      piVar2 = (int *)((longlong)plVar3 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*plVar3 + 8))();
      }
    }
  }
  plVar3 = plRam0000000180879498;
  plRam0000000180879498 = (longlong *)0x0;
  uRam0000000180879490 = 0;
  if (plVar3 != (longlong *)0x0) {
    LOCK();
    plVar1 = plVar3 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 == 0) {
      (**(code **)*plVar3)(plVar3);
      LOCK();
      piVar2 = (int *)((longlong)plVar3 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*plVar3 + 8))();
      }
    }
  }
  plVar3 = plRam00000001808794a8;
  plRam00000001808794a8 = (longlong *)0x0;
  uRam00000001808794a0 = 0;
  if (plVar3 != (longlong *)0x0) {
    LOCK();
    plVar1 = plVar3 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 == 0) {
      (**(code **)*plVar3)(plVar3);
      LOCK();
      piVar2 = (int *)((longlong)plVar3 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*plVar3 + 8))();
      }
    }
  }
  return 0x180879460;
}

