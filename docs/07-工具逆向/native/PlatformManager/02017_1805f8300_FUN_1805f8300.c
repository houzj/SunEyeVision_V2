
longlong *
FUN_1805f8300(longlong param_1,longlong *param_2,int param_3,int param_4,undefined4 *param_5)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  char cVar4;
  undefined8 uVar5;
  undefined8 *puVar6;
  longlong lVar7;
  longlong lStack_98;
  longlong *plStack_90;
  longlong lStack_88;
  longlong *plStack_80;
  longlong lStack_78;
  longlong *plStack_70;
  undefined4 uStack_68;
  longlong *plStack_58;
  longlong *plStack_48;
  longlong *plStack_38;
  undefined8 uStack_30;
  undefined1 auStack_28 [8];
  longlong *plStack_20;
  
  uStack_30 = 0xfffffffffffffffe;
  *param_5 = 10999;
  *param_2 = 0;
  param_2[1] = 0;
  uStack_68 = 1;
  if (param_3 == 1) {
    if (param_4 - 10000U < 999) {
      FUN_1805dd580(param_1,&lStack_78,param_4);
      if (lStack_78 == 0) {
        cVar4 = FUN_18057a5b0(4);
        if (cVar4 != '\0') {
          uVar5 = FUN_18057a310();
          FUN_18057a4b0(uVar5,4,&UNK_1807ce940,&UNK_1807dc018,0x2658,param_4);
        }
      }
      else {
        if (plStack_70 != (longlong *)0x0) {
          LOCK();
          *(int *)(plStack_70 + 1) = (int)plStack_70[1] + 1;
          UNLOCK();
        }
        plVar3 = (longlong *)param_2[1];
        param_2[1] = (longlong)plStack_70;
        *param_2 = lStack_78;
        plStack_38 = plVar3;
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
              (**(code **)(*plStack_38 + 8))();
            }
          }
        }
      }
      plVar3 = plStack_70;
      if (plStack_70 == (longlong *)0x0) {
        return param_2;
      }
      LOCK();
      plVar1 = plStack_70 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 != 0) {
        return param_2;
      }
      (**(code **)*plStack_70)(plStack_70);
      LOCK();
      piVar2 = (int *)((longlong)plVar3 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 != 0) {
        return param_2;
      }
      (**(code **)(*plStack_70 + 8))();
      return param_2;
    }
  }
  else if (param_3 == 0x14) {
    if (param_4 - 21000U < 999) {
      FUN_1806985d0(param_1 + 0x7d490,&lStack_88,param_4);
      if (lStack_88 == 0) {
        cVar4 = FUN_18057a5b0(4);
        if (cVar4 != '\0') {
          uVar5 = FUN_18057a310();
          FUN_18057a4b0(uVar5,4,&UNK_1807d6730,&UNK_1807dc018,0x2662,param_4);
        }
      }
      else {
        if (plStack_80 != (longlong *)0x0) {
          LOCK();
          *(int *)(plStack_80 + 1) = (int)plStack_80[1] + 1;
          UNLOCK();
        }
        plVar3 = (longlong *)param_2[1];
        param_2[1] = (longlong)plStack_80;
        *param_2 = lStack_88;
        plStack_58 = plVar3;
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
              (**(code **)(*plStack_58 + 8))();
            }
          }
        }
      }
      plVar3 = plStack_80;
      if (plStack_80 == (longlong *)0x0) {
        return param_2;
      }
      LOCK();
      plVar1 = plStack_80 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 != 0) {
        return param_2;
      }
      (**(code **)*plStack_80)(plStack_80);
      LOCK();
      piVar2 = (int *)((longlong)plVar3 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 != 0) {
        return param_2;
      }
      (**(code **)(*plStack_80 + 8))();
      return param_2;
    }
    if (param_4 - 0x18a88U < 4000) {
      *param_5 = 100000;
      if ((uRam0000000180879578 & 1) == 0) {
        uRam0000000180879578 = uRam0000000180879578 | 1;
        FUN_1805a6e80();
        FUN_180745c88(&UNK_18075e9f0);
      }
      puVar6 = (undefined8 *)FUN_1805a8080(0x180879460,auStack_28);
      lVar7 = (**(code **)(*(longlong *)*puVar6 + 0x60))();
      if (plStack_20 != (longlong *)0x0) {
        LOCK();
        plVar3 = plStack_20 + 1;
        *(int *)plVar3 = (int)*plVar3 + -1;
        UNLOCK();
        if ((int)*plVar3 == 0) {
          (**(code **)*plStack_20)(plStack_20);
          LOCK();
          piVar2 = (int *)((longlong)plStack_20 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plStack_20 + 8))(plStack_20);
          }
        }
      }
      if (lVar7 == 0) {
        cVar4 = FUN_18057a5b0(4);
        if (cVar4 == '\0') {
          return param_2;
        }
        uVar5 = FUN_18057a310();
        FUN_18057a4b0(uVar5,4,&UNK_1807dc168,&UNK_1807dc018,0x266e);
        return param_2;
      }
      FUN_1806985d0(lVar7,&lStack_98,param_4);
      if (lStack_98 == 0) {
        cVar4 = FUN_18057a5b0(4);
        if (cVar4 != '\0') {
          uVar5 = FUN_18057a310();
          FUN_18057a4b0(uVar5,4,&UNK_1807dc140,&UNK_1807dc018,0x2674,param_4);
        }
      }
      else {
        if (plStack_90 != (longlong *)0x0) {
          LOCK();
          *(int *)(plStack_90 + 1) = (int)plStack_90[1] + 1;
          UNLOCK();
        }
        plVar3 = (longlong *)param_2[1];
        param_2[1] = (longlong)plStack_90;
        *param_2 = lStack_98;
        plStack_48 = plVar3;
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
              (**(code **)(*plStack_48 + 8))();
            }
          }
        }
      }
      plVar3 = plStack_90;
      if (plStack_90 == (longlong *)0x0) {
        return param_2;
      }
      LOCK();
      plVar1 = plStack_90 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 != 0) {
        return param_2;
      }
      (**(code **)*plStack_90)(plStack_90);
      LOCK();
      piVar2 = (int *)((longlong)plVar3 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 != 0) {
        return param_2;
      }
      (**(code **)(*plStack_90 + 8))();
      return param_2;
    }
  }
  cVar4 = FUN_18057a5b0(4);
  if (cVar4 != '\0') {
    uVar5 = FUN_18057a310();
    FUN_18057a4b0(uVar5,4,&UNK_1807dc108,&UNK_1807dc018,0x267b,param_3,param_4);
  }
  return param_2;
}

