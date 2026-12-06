
void FUN_1806a93a0(void)

{
  char cVar1;
  longlong *plVar2;
  longlong *plVar3;
  longlong *plVar4;
  longlong *plVar5;
  
  EnterCriticalSection(0x180976908);
  plVar5 = (longlong *)*plRam0000000180976930;
  plVar4 = plRam0000000180976930;
  if (plVar5 != plRam0000000180976930) {
    do {
      if (plVar5[6] != 0) {
        UnmapViewOfFile(plVar5[6]);
        plVar5[6] = 0;
        plVar4 = plRam0000000180976930;
      }
      if (plVar5[5] != 0) {
        CloseHandle(plVar5[5]);
        plVar5[5] = 0;
        plVar4 = plRam0000000180976930;
      }
      if (*(char *)((longlong)plVar5 + 0x19) == '\0') {
        plVar2 = (longlong *)plVar5[2];
        if (*(char *)((longlong)plVar2 + 0x19) == '\0') {
          cVar1 = *(char *)(*plVar2 + 0x19);
          plVar5 = plVar2;
          plVar2 = (longlong *)*plVar2;
          while (cVar1 == '\0') {
            cVar1 = *(char *)(*plVar2 + 0x19);
            plVar5 = plVar2;
            plVar2 = (longlong *)*plVar2;
          }
        }
        else {
          cVar1 = *(char *)(plVar5[1] + 0x19);
          plVar3 = (longlong *)plVar5[1];
          plVar2 = plVar5;
          while ((plVar5 = plVar3, cVar1 == '\0' && (plVar2 == (longlong *)plVar5[2]))) {
            cVar1 = *(char *)(plVar5[1] + 0x19);
            plVar3 = (longlong *)plVar5[1];
            plVar2 = plVar5;
          }
        }
      }
    } while (plVar5 != plVar4);
  }
  cVar1 = *(char *)(plVar4[1] + 0x19);
  plVar5 = (longlong *)plVar4[1];
  while (cVar1 == '\0') {
    FUN_1806a9780(0x180976930,plVar5[2]);
    plVar4 = (longlong *)*plVar5;
    if (0xf < (ulonglong)plVar5[10]) {
      __3_YAXPEAX_Z(plVar5[7]);
    }
    plVar5[10] = 0xf;
    plVar5[9] = 0;
    *(undefined1 *)(plVar5 + 7) = 0;
    __3_YAXPEAX_Z(plVar5);
    cVar1 = *(char *)((longlong)plVar4 + 0x19);
    plVar5 = plVar4;
    plVar4 = plRam0000000180976930;
  }
  plVar4[1] = (longlong)plVar4;
  *plRam0000000180976930 = (longlong)plRam0000000180976930;
  plRam0000000180976930[2] = (longlong)plRam0000000180976930;
  uRam0000000180976938 = 0;
                    /* WARNING: Could not recover jumptable at 0x0001806a9514. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  LeaveCriticalSection(0x180976908);
  return;
}

