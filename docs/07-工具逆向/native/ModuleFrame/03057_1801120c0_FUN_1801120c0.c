
undefined8
FUN_1801120c0(longlong param_1,undefined4 param_2,undefined8 param_3,undefined8 param_4,
             undefined8 param_5)

{
  int *piVar1;
  longlong *plVar2;
  longlong *plVar3;
  char cVar4;
  longlong *plVar5;
  undefined8 uVar6;
  undefined1 *puVar7;
  longlong *plVar8;
  undefined4 local_res10 [2];
  longlong local_68;
  longlong *local_60;
  undefined1 local_58 [16];
  undefined1 local_48 [16];
  undefined1 local_38 [16];
  
  local_res10[0] = param_2;
  cVar4 = FUN_180110a80();
  if (cVar4 == '\0') {
    return 0xe0000322;
  }
  plVar5 = (longlong *)FUN_18009e380(param_1 + 0xd0,local_res10);
  plVar8 = *(longlong **)*plVar5;
  if (plVar8 != (longlong *)*plVar5) {
    do {
      FUN_18010aa90(param_1,&local_68,*(undefined4 *)((longlong)plVar8 + 0x1c));
      plVar2 = local_60;
      if (local_68 == 0) {
        if (local_60 != (longlong *)0x0) {
          LOCK();
          plVar3 = local_60 + 1;
          *(int *)plVar3 = (int)*plVar3 + -1;
          UNLOCK();
          if ((int)*plVar3 == 0) {
            (**(code **)*local_60)(local_60);
            LOCK();
            piVar1 = (int *)((longlong)plVar2 + 0xc);
            *piVar1 = *piVar1 + -1;
            UNLOCK();
            if (*piVar1 == 0) {
              (**(code **)(*local_60 + 8))();
            }
          }
        }
        cVar4 = FUN_180110a00(param_1,*(undefined4 *)((longlong)plVar8 + 0x1c));
        if (cVar4 != '\0') {
          puVar7 = local_58;
          uVar6 = param_4;
          goto LAB_1801121ee;
        }
        cVar4 = FUN_180110a80(param_1,*(undefined4 *)((longlong)plVar8 + 0x1c));
        if (cVar4 != '\0') {
          puVar7 = local_48;
          uVar6 = param_5;
          goto LAB_1801121ee;
        }
      }
      else {
        if (local_60 != (longlong *)0x0) {
          LOCK();
          plVar3 = local_60 + 1;
          *(int *)plVar3 = (int)*plVar3 + -1;
          UNLOCK();
          if ((int)*plVar3 == 0) {
            (**(code **)*local_60)(local_60);
            LOCK();
            piVar1 = (int *)((longlong)plVar2 + 0xc);
            *piVar1 = *piVar1 + -1;
            UNLOCK();
            if (*piVar1 == 0) {
              (**(code **)(*local_60 + 8))();
            }
          }
        }
        puVar7 = local_38;
        uVar6 = param_3;
LAB_1801121ee:
        FUN_180071bb0(uVar6,puVar7,0,(longlong)plVar8 + 0x1c,DAT_1802b2205);
      }
      if (*(char *)((longlong)plVar8 + 0x19) == '\0') {
        plVar2 = (longlong *)plVar8[2];
        if (*(char *)((longlong)plVar2 + 0x19) == '\0') {
          cVar4 = *(char *)(*plVar2 + 0x19);
          plVar8 = plVar2;
          plVar2 = (longlong *)*plVar2;
          while (cVar4 == '\0') {
            cVar4 = *(char *)(*plVar2 + 0x19);
            plVar8 = plVar2;
            plVar2 = (longlong *)*plVar2;
          }
        }
        else {
          cVar4 = *(char *)(plVar8[1] + 0x19);
          plVar3 = (longlong *)plVar8[1];
          plVar2 = plVar8;
          while ((plVar8 = plVar3, cVar4 == '\0' && (plVar2 == (longlong *)plVar8[2]))) {
            cVar4 = *(char *)(plVar8[1] + 0x19);
            plVar3 = (longlong *)plVar8[1];
            plVar2 = plVar8;
          }
        }
      }
    } while (plVar8 != (longlong *)*plVar5);
  }
  return 0;
}

