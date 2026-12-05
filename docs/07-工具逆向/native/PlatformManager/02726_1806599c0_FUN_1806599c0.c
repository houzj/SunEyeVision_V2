
undefined8
FUN_1806599c0(undefined8 param_1,int param_2,undefined4 *param_3,int *param_4,longlong *param_5)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  char cVar4;
  int iVar5;
  undefined8 uVar6;
  longlong *plStack_40;
  longlong *plStack_38;
  undefined1 auStack_30 [8];
  longlong *plStack_28;
  undefined1 auStack_20 [8];
  longlong *plStack_18;
  
  if (param_2 - 10000U < 999) {
    if ((uRam000000018087957c & 1) == 0) {
      uRam000000018087957c = uRam000000018087957c | 1;
      FUN_1805d2e40();
      FUN_180745c88(&UNK_18075ec30);
    }
    uVar6 = FUN_1805dd580(0x180879580,auStack_30,param_2);
    FUN_180581950(param_5,uVar6);
    if (plStack_28 != (longlong *)0x0) {
      LOCK();
      plVar1 = plStack_28 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*plStack_28)(plStack_28);
        LOCK();
        piVar2 = (int *)((longlong)plStack_28 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*plStack_28 + 8))(plStack_28);
        }
      }
    }
    if (*param_5 == 0) {
      cVar4 = FUN_18057a5b0(4);
      if (cVar4 != '\0') {
        uVar6 = FUN_18057a310();
        FUN_18057a4b0(uVar6,4,&UNK_1807ce940,&UNK_1807e6690,0x119,param_2);
      }
      return 0xe0000316;
    }
    *param_4 = param_2;
code_r0x000180659c6a:
    uVar6 = 0;
  }
  else {
    if (0x3e6 < param_2 - 21000U) {
      return 0xe0000007;
    }
    *param_3 = 0x14;
    if ((uRam000000018087957c & 1) == 0) {
      uRam000000018087957c = uRam000000018087957c | 1;
      FUN_1805d2e40();
      FUN_180745c88(&UNK_18075ec30);
    }
    FUN_1805d6520(0x180879580,&plStack_40,param_2);
    if (plStack_40 == (longlong *)0x0) {
      cVar4 = FUN_18057a5b0(4);
      if (cVar4 != '\0') {
        uVar6 = FUN_18057a310();
        FUN_18057a4b0(uVar6,4,&UNK_1807d6730,&UNK_1807e6690,0x124,param_2);
      }
      uVar6 = 0xe0000322;
    }
    else {
      iVar5 = (**(code **)(*plStack_40 + 0xf0))();
      *param_4 = iVar5;
      uVar6 = FUN_1805d32d0();
      uVar6 = FUN_1805dd580(uVar6,auStack_20,iVar5);
      FUN_180581950(param_5,uVar6);
      if (plStack_18 != (longlong *)0x0) {
        LOCK();
        plVar1 = plStack_18 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plStack_18)(plStack_18);
          LOCK();
          piVar2 = (int *)((longlong)plStack_18 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plStack_18 + 8))(plStack_18);
          }
        }
      }
      plVar1 = plStack_38;
      if (*param_5 != 0) {
        if (plStack_38 != (longlong *)0x0) {
          LOCK();
          plVar3 = plStack_38 + 1;
          *(int *)plVar3 = (int)*plVar3 + -1;
          UNLOCK();
          if ((int)*plVar3 == 0) {
            (**(code **)*plStack_38)(plStack_38);
            LOCK();
            piVar2 = (int *)((longlong)plVar1 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*plStack_38 + 8))();
            }
          }
        }
        goto code_r0x000180659c6a;
      }
      cVar4 = FUN_18057a5b0(4);
      if (cVar4 != '\0') {
        uVar6 = FUN_18057a310();
        FUN_18057a4b0(uVar6,4,&UNK_1807d6878,&UNK_1807e6690,299,*param_4,param_2);
      }
      uVar6 = 0xe0000316;
    }
    plVar1 = plStack_38;
    if (plStack_38 != (longlong *)0x0) {
      LOCK();
      plVar3 = plStack_38 + 1;
      *(int *)plVar3 = (int)*plVar3 + -1;
      UNLOCK();
      if ((int)*plVar3 == 0) {
        (**(code **)*plStack_38)(plStack_38);
        LOCK();
        piVar2 = (int *)((longlong)plVar1 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*plStack_38 + 8))();
        }
      }
    }
  }
  return uVar6;
}

