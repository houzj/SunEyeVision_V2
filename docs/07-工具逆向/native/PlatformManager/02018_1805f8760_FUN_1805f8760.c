
longlong * FUN_1805f8760(undefined8 param_1,longlong *param_2,int param_3)

{
  longlong *plVar1;
  int *piVar2;
  char cVar3;
  int iVar4;
  undefined4 uVar5;
  undefined8 uVar6;
  undefined1 auStackX_18 [16];
  undefined8 in_stack_ffffffffffffff88;
  undefined1 *puVar7;
  undefined4 uVar8;
  longlong *plStack_48;
  longlong *plStack_40;
  undefined1 auStack_38 [8];
  longlong *plStack_30;
  
  uVar5 = (undefined4)((ulonglong)in_stack_ffffffffffffff88 >> 0x20);
  *param_2 = 0;
  param_2[1] = 0;
  uVar6 = 1;
  if (param_3 - 24000U < 1999) {
    iVar4 = param_3 + -14000;
  }
  else {
    if (param_3 - 26000U < 1999) {
      iVar4 = param_3 + -16000;
      uVar5 = 0x1a;
      goto code_r0x0001805f8800;
    }
    if (param_3 - 31000U < 2999) {
      iVar4 = param_3 + -10000;
    }
    else {
      if (0xf9e < param_3 - 0x19a28U) {
        cVar3 = FUN_18057a5b0(4);
        if (cVar3 != '\0') {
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
          uVar6 = CONCAT44(uVar5,0x83c);
          FUN_18057a4b0(0x180879360,4,&UNK_1807cb000,&UNK_1807cafe8,uVar6,param_3);
          uVar5 = (undefined4)((ulonglong)uVar6 >> 0x20);
        }
        cVar3 = FUN_18057a5b0(4);
        if (cVar3 == '\0') {
          return param_2;
        }
        uVar6 = FUN_18057a310();
        FUN_18057a4b0(uVar6,4,&UNK_1807dc278,&UNK_1807dc0d0,CONCAT44(uVar5,0x268c));
        return param_2;
      }
      iVar4 = param_3 + -4000;
    }
    uVar6 = 0x14;
  }
  uVar5 = 0x19;
code_r0x0001805f8800:
  puVar7 = auStackX_18;
  FUN_1805f8300(param_1,&plStack_48,uVar6,iVar4,puVar7);
  uVar8 = (undefined4)((ulonglong)puVar7 >> 0x20);
  if (plStack_48 == (longlong *)0x0) {
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 != '\0') {
      uVar6 = FUN_18057a310();
      FUN_18057a4b0(uVar6,4,&UNK_1807db7c0,&UNK_1807dc0d0,CONCAT44(uVar8,0x2694),iVar4);
    }
  }
  else {
    uVar6 = (**(code **)(*plStack_48 + 0x148))(plStack_48,auStack_38,uVar5);
    FUN_180581950(param_2,uVar6);
    if (plStack_30 != (longlong *)0x0) {
      LOCK();
      plVar1 = plStack_30 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*plStack_30)(plStack_30);
        LOCK();
        piVar2 = (int *)((longlong)plStack_30 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*plStack_30 + 8))(plStack_30);
        }
      }
    }
    if ((*param_2 == 0) && (cVar3 = FUN_18057a5b0(4), cVar3 != '\0')) {
      uVar6 = FUN_18057a310();
      FUN_18057a4b0(uVar6,4,&UNK_1807dc230,&UNK_1807dc0d0,CONCAT44(uVar8,0x269b),iVar4,uVar5,param_3
                   );
    }
  }
  if (plStack_40 != (longlong *)0x0) {
    LOCK();
    plVar1 = plStack_40 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 == 0) {
      (**(code **)*plStack_40)(plStack_40);
      LOCK();
      piVar2 = (int *)((longlong)plStack_40 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*plStack_40 + 8))(plStack_40);
      }
    }
  }
  return param_2;
}

