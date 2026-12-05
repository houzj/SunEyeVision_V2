
longlong FUN_1800f4fa0(undefined8 param_1,undefined8 param_2,longlong param_3,int param_4)

{
  longlong *plVar1;
  int *piVar2;
  char *pcVar3;
  longlong lVar4;
  longlong lVar5;
  longlong lVar6;
  longlong *local_40;
  longlong *local_38;
  undefined1 local_30 [16];
  undefined8 local_20;
  undefined8 local_18;
  
  FUN_1800f75f0(param_1,&local_40,param_2,param_4,0xfffffffffffffffe);
  if (local_40 == (longlong *)0x0) {
    lVar5 = 0xe0000003;
  }
  else {
    (**(code **)(*local_40 + 8))();
    lVar5 = 0;
    lVar4 = lVar5;
    if (0 < (longlong)param_4) {
      do {
        pcVar3 = *(char **)(param_3 + lVar4 * 8);
        local_18 = 0xf;
        local_20 = 0;
        local_30[0] = 0;
        lVar6 = lVar5;
        if (*pcVar3 != '\0') {
          lVar6 = -1;
          do {
            lVar6 = lVar6 + 1;
          } while (pcVar3[lVar6] != '\0');
        }
        FUN_180006300(local_30,pcVar3,lVar6);
        FUN_1800100f0(local_40,local_30);
        lVar4 = lVar4 + 1;
      } while (lVar4 < param_4);
    }
  }
  if (local_38 != (longlong *)0x0) {
    LOCK();
    plVar1 = local_38 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 == 0) {
      (**(code **)*local_38)(local_38);
      LOCK();
      piVar2 = (int *)((longlong)local_38 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*local_38 + 8))(local_38);
      }
    }
  }
  return lVar5;
}

