
void FUN_180616390(longlong param_1)

{
  int *piVar1;
  longlong *plVar2;
  longlong *plVar3;
  char cVar4;
  undefined8 uVar5;
  longlong *plVar6;
  undefined4 extraout_XMM0_Da;
  undefined4 uVar7;
  
  cVar4 = FUN_18057a5b0(2);
  if (cVar4 != '\0') {
    uVar5 = FUN_18057a310();
    FUN_18057a4b0(uVar5,2,&UNK_1807de2f0,&UNK_1807de320,0x777);
  }
  if ((uRam00000001809767c4 & 1) == 0) {
    uRam00000001809767c4 = uRam00000001809767c4 | 1;
    FUN_1806a07f0();
    FUN_180745c88(&UNK_18075f4b0);
  }
  cVar4 = FUN_18057a5b0(2);
  uVar7 = extraout_XMM0_Da;
  if (cVar4 != '\0') {
    uVar5 = FUN_18057a310();
    uVar7 = FUN_18057a4b0(uVar5,2,&UNK_1807eabc8,&UNK_1807eab68,0x5f);
  }
  plVar6 = (longlong *)*plRam00000001809767e8;
  if (plVar6 != plRam00000001809767e8) {
    do {
      uVar7 = FUN_1806a14b0(uVar7,plVar6[5] + 0xc0,0x180976830);
      if (*(char *)((longlong)plVar6 + 0x19) == '\0') {
        plVar2 = (longlong *)plVar6[2];
        if (*(char *)((longlong)plVar2 + 0x19) == '\0') {
          cVar4 = *(char *)(*plVar2 + 0x19);
          plVar6 = plVar2;
          plVar2 = (longlong *)*plVar2;
          while (cVar4 == '\0') {
            cVar4 = *(char *)(*plVar2 + 0x19);
            plVar6 = plVar2;
            plVar2 = (longlong *)*plVar2;
          }
        }
        else {
          cVar4 = *(char *)(plVar6[1] + 0x19);
          plVar3 = (longlong *)plVar6[1];
          plVar2 = plVar6;
          while ((plVar6 = plVar3, cVar4 == '\0' && (plVar2 == (longlong *)plVar6[2]))) {
            cVar4 = *(char *)(plVar6[1] + 0x19);
            plVar3 = (longlong *)plVar6[1];
            plVar2 = plVar6;
          }
        }
      }
    } while (plVar6 != plRam00000001809767e8);
  }
  FUN_1806a0f80(0x1809767d0,2);
  FUN_1806a0f80(0x1809767d0,3);
  cVar4 = FUN_18057a5b0(2);
  if (cVar4 != '\0') {
    uVar5 = FUN_18057a310();
    FUN_18057a4b0(uVar5,2,&UNK_1807eab98,&UNK_1807eab68,0x66);
  }
  if ((uRam00000001808793f0 & 1) == 0) {
    uRam00000001808793f0 = uRam00000001808793f0 | 1;
    FUN_18057a640();
    FUN_180745c88(&UNK_18075e4f0);
  }
  FUN_180582c10(0x180879408,&UNK_1807c92c0,0);
  FUN_180582c10(0x180879428,&UNK_1807c92c0,0);
  if ((uRam0000000180976944 & 1) == 0) {
    uRam0000000180976944 = uRam0000000180976944 | 1;
    puRam0000000180976948 = &UNK_1807ecd40;
    uRam0000000180976950 = 0;
    plRam0000000180976958 = (longlong *)0x0;
    FUN_180745c88(FUN_18075fac0);
  }
  plVar6 = plRam0000000180976958;
  plRam0000000180976958 = (longlong *)0x0;
  uRam0000000180976950 = 0;
  if (plVar6 != (longlong *)0x0) {
    LOCK();
    plVar2 = plVar6 + 1;
    *(int *)plVar2 = (int)*plVar2 + -1;
    UNLOCK();
    if ((int)*plVar2 == 0) {
      (**(code **)*plVar6)(plVar6);
      LOCK();
      piVar1 = (int *)((longlong)plVar6 + 0xc);
      *piVar1 = *piVar1 + -1;
      UNLOCK();
      if (*piVar1 == 0) {
        (**(code **)(*plVar6 + 8))();
      }
    }
  }
  FUN_180742930(param_1 + 0x7fc58);
  FUN_180742930(param_1 + 0x7fc70);
  cVar4 = FUN_18057a5b0(2);
  if (cVar4 != '\0') {
    uVar5 = FUN_18057a310();
    FUN_18057a4b0(uVar5,2,&UNK_1807de2c0,&UNK_1807de320,0x789);
  }
  return;
}

