
undefined8 FUN_1806a1090(longlong param_1,undefined8 param_2)

{
  int *piVar1;
  longlong *plVar2;
  longlong lVar3;
  longlong *plVar4;
  char cVar5;
  int iVar6;
  longlong *plVar7;
  undefined4 in_XMM0_Da;
  undefined4 extraout_XMM0_Da;
  undefined4 extraout_XMM0_Da_00;
  
  plVar7 = (longlong *)**(longlong **)(param_1 + 0x18);
  if (plVar7 != *(longlong **)(param_1 + 0x18)) {
    do {
      iVar6 = FUN_1806a1330(in_XMM0_Da,plVar7[5] + 0xc0,param_2);
      in_XMM0_Da = extraout_XMM0_Da;
      if ((iVar6 != 0) &&
         (cVar5 = FUN_18057a5b0(4), in_XMM0_Da = extraout_XMM0_Da_00, cVar5 != '\0')) {
        if ((uRam00000001808793b0 & 1) == 0) {
          uRam00000001808793b0 = uRam00000001808793b0 | 1;
          uRam0000000180879360 = 1;
          lRam0000000180879368 = 0;
          plRam0000000180879370 = (longlong *)0x0;
          uRam0000000180879378 = 0;
          uRam0000000180879380 = 0;
          uRam0000000180879388 = 0;
          uRam0000000180879390 = 0;
          uRam0000000180879398 = 0;
          uRam00000001808793a0 = 0;
          FUN_180745c88(&UNK_18075e4e0);
        }
        in_XMM0_Da = FUN_18057a4b0(0x180879360,4,&UNK_1807eae60,&UNK_1807eae80,0xda);
      }
      if ((uRam00000001808793b0 & 1) == 0) {
        uRam00000001808793b0 = uRam00000001808793b0 | 1;
        uRam0000000180879360 = 1;
        lRam0000000180879368 = 0;
        plRam0000000180879370 = (longlong *)0x0;
        uRam0000000180879378 = 0;
        uRam0000000180879380 = 0;
        uRam0000000180879388 = 0;
        uRam0000000180879390 = 0;
        uRam0000000180879398 = 0;
        uRam00000001808793a0 = 0;
        in_XMM0_Da = FUN_180745c88(&UNK_18075e4e0);
      }
      plVar2 = plRam0000000180879370;
      lVar3 = lRam0000000180879368;
      if (plRam0000000180879370 != (longlong *)0x0) {
        LOCK();
        *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
        UNLOCK();
      }
      if (lVar3 == 0) {
        if (plVar2 != (longlong *)0x0) {
          LOCK();
          plVar4 = plVar2 + 1;
          *(int *)plVar4 = (int)*plVar4 + -1;
          UNLOCK();
          if ((int)*plVar4 == 0) {
            in_XMM0_Da = (**(code **)*plVar2)(plVar2);
            LOCK();
            piVar1 = (int *)((longlong)plVar2 + 0xc);
            *piVar1 = *piVar1 + -1;
            UNLOCK();
            if (*piVar1 == 0) {
              in_XMM0_Da = (**(code **)(*plVar2 + 8))(plVar2);
            }
          }
        }
      }
      else {
        iVar6 = *(int *)(lVar3 + 0x40);
        if (plVar2 != (longlong *)0x0) {
          LOCK();
          plVar4 = plVar2 + 1;
          *(int *)plVar4 = (int)*plVar4 + -1;
          UNLOCK();
          if ((int)*plVar4 == 0) {
            in_XMM0_Da = (**(code **)*plVar2)(plVar2);
            LOCK();
            piVar1 = (int *)((longlong)plVar2 + 0xc);
            *piVar1 = *piVar1 + -1;
            UNLOCK();
            if (*piVar1 == 0) {
              in_XMM0_Da = (**(code **)(*plVar2 + 8))(plVar2);
            }
          }
        }
        if (iVar6 < 3) {
          if ((uRam00000001808793b0 & 1) == 0) {
            uRam00000001808793b0 = uRam00000001808793b0 | 1;
            uRam0000000180879360 = 1;
            lRam0000000180879368 = 0;
            plRam0000000180879370 = (longlong *)0x0;
            uRam0000000180879378 = 0;
            uRam0000000180879380 = 0;
            uRam0000000180879388 = 0;
            uRam0000000180879390 = 0;
            uRam0000000180879398 = 0;
            uRam00000001808793a0 = 0;
            FUN_180745c88(&UNK_18075e4e0);
          }
          in_XMM0_Da = FUN_18057a4b0(0x180879360,2,&UNK_1807eaec0,&UNK_1807eae80,0xdc);
        }
      }
      if (*(char *)((longlong)plVar7 + 0x19) == '\0') {
        plVar2 = (longlong *)plVar7[2];
        if (*(char *)((longlong)plVar2 + 0x19) == '\0') {
          cVar5 = *(char *)(*plVar2 + 0x19);
          plVar7 = plVar2;
          plVar2 = (longlong *)*plVar2;
          while (cVar5 == '\0') {
            cVar5 = *(char *)(*plVar2 + 0x19);
            plVar7 = plVar2;
            plVar2 = (longlong *)*plVar2;
          }
        }
        else {
          cVar5 = *(char *)(plVar7[1] + 0x19);
          plVar4 = (longlong *)plVar7[1];
          plVar2 = plVar7;
          while ((plVar7 = plVar4, cVar5 == '\0' && (plVar2 == (longlong *)plVar7[2]))) {
            cVar5 = *(char *)(plVar7[1] + 0x19);
            plVar4 = (longlong *)plVar7[1];
            plVar2 = plVar7;
          }
        }
      }
    } while (plVar7 != *(longlong **)(param_1 + 0x18));
  }
  return 0;
}

