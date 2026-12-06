
undefined8
FUN_18012e090(undefined8 param_1,undefined4 param_2,undefined8 *param_3,longlong *param_4,
             longlong param_5)

{
  longlong *plVar1;
  int *piVar2;
  longlong lVar3;
  char cVar4;
  undefined8 uVar5;
  undefined8 in_stack_ffffffffffffff70;
  undefined4 uVar6;
  undefined1 local_78 [8];
  longlong *local_70;
  undefined1 local_68 [8];
  longlong *local_60;
  undefined1 local_58 [8];
  longlong *local_50;
  undefined1 local_48 [8];
  longlong *local_40;
  undefined1 local_38 [8];
  longlong *local_30;
  undefined1 local_28 [8];
  longlong *local_20;
  undefined1 local_18 [8];
  longlong *local_10;
  
  uVar6 = (undefined4)((ulonglong)in_stack_ffffffffffffff70 >> 0x20);
  lVar3 = *param_4;
  if (lVar3 == 0) {
    cVar4 = FUN_18001dbc0(4);
    if (cVar4 != '\0') {
      if (0xf < (ulonglong)param_3[3]) {
        param_3 = (undefined8 *)*param_3;
      }
      uVar5 = FUN_18001db50();
      FUN_180015b40(uVar5,4,"[%s@%d] The ModuleRst is null, output name[%s]",
                    "CUserModuleDelegate::GetModuleOutputRstPtrWithType",0xfe3,param_3);
    }
    uVar5 = 0xe000031b;
  }
  else {
    switch(param_2) {
    case 1:
      uVar5 = FUN_1800f7840(lVar3,local_78);
      FUN_18001d870(param_5 + 0x20,uVar5);
      if (local_70 != (longlong *)0x0) {
        LOCK();
        plVar1 = local_70 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*local_70)(local_70);
          LOCK();
          piVar2 = (int *)((longlong)local_70 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*local_70 + 8))(local_70);
          }
        }
      }
      if (*(longlong *)(param_5 + 0x20) != 0) {
        return 0;
      }
      cVar4 = FUN_18001dbc0(4);
      if (cVar4 != '\0') {
        uVar5 = FUN_18001db50();
        FUN_180015b40(uVar5,4,"[%s@%d] Get int result ptr fail, out of memory",
                      "CUserModuleDelegate::GetModuleOutputRstPtrWithType",0xfef);
      }
      break;
    case 2:
      uVar5 = FUN_1800f79e0(lVar3,local_68);
      FUN_18001d870(param_5 + 0x30,uVar5);
      if (local_60 != (longlong *)0x0) {
        LOCK();
        plVar1 = local_60 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*local_60)(local_60);
          LOCK();
          piVar2 = (int *)((longlong)local_60 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*local_60 + 8))(local_60);
          }
        }
      }
      if (*(longlong *)(param_5 + 0x30) != 0) {
        return 0;
      }
      cVar4 = FUN_18001dbc0(4);
      if (cVar4 != '\0') {
        uVar5 = FUN_18001db50();
        FUN_180015b40(uVar5,4,"[%s@%d] Get float result ptr fail, out of memory",
                      "CUserModuleDelegate::GetModuleOutputRstPtrWithType",0xff9);
        return 0xe0000003;
      }
      break;
    case 3:
      uVar5 = FUN_1800f75f0(lVar3,local_48);
      FUN_18001d870(param_5 + 0x40,uVar5);
      if (local_40 != (longlong *)0x0) {
        LOCK();
        plVar1 = local_40 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*local_40)(local_40);
          LOCK();
          piVar2 = (int *)((longlong)local_40 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*local_40 + 8))(local_40);
          }
        }
      }
      if (*(longlong *)(param_5 + 0x40) != 0) {
        return 0;
      }
      cVar4 = FUN_18001dbc0(4);
      if (cVar4 != '\0') {
        uVar5 = FUN_18001db50();
        FUN_180015b40(uVar5,4,"[%s@%d] Get string result ptr fail, out of memory",
                      "CUserModuleDelegate::GetModuleOutputRstPtrWithType",0x100d);
        return 0xe0000003;
      }
      break;
    case 4:
      uVar5 = FUN_1800f7d40(lVar3,local_38);
      FUN_18001d870(param_5 + 0x50,uVar5);
      if (local_30 != (longlong *)0x0) {
        LOCK();
        plVar1 = local_30 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*local_30)(local_30);
          LOCK();
          piVar2 = (int *)((longlong)local_30 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*local_30 + 8))(local_30);
          }
        }
      }
      if (*(longlong *)(param_5 + 0x50) != 0) {
        return 0;
      }
      cVar4 = FUN_18001dbc0(4);
      if (cVar4 != '\0') {
        uVar5 = FUN_18001db50();
        FUN_180015b40(uVar5,4,"[%s@%d] Get image result ptr fail, out of memory",
                      "CUserModuleDelegate::GetModuleOutputRstPtrWithType",0x1017);
        return 0xe0000003;
      }
      break;
    case 5:
      uVar5 = FUN_1800f7ef0(lVar3,local_28);
      FUN_18001d870(param_5 + 0x60,uVar5);
      if (local_20 != (longlong *)0x0) {
        LOCK();
        plVar1 = local_20 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*local_20)(local_20);
          LOCK();
          piVar2 = (int *)((longlong)local_20 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*local_20 + 8))(local_20);
          }
        }
      }
      if (*(longlong *)(param_5 + 0x60) != 0) {
        return 0;
      }
      cVar4 = FUN_18001dbc0(4);
      if (cVar4 != '\0') {
        uVar5 = FUN_18001db50();
        FUN_180015b40(uVar5,4,"[%s@%d] Get pointset result ptr fail, out of memory",
                      "CUserModuleDelegate::GetModuleOutputRstPtrWithType",0x1021);
        return 0xe0000003;
      }
      break;
    case 6:
      uVar5 = FUN_1800f80a0(lVar3,local_18);
      FUN_18001d870(param_5 + 0x70,uVar5);
      if (local_10 != (longlong *)0x0) {
        LOCK();
        plVar1 = local_10 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*local_10)(local_10);
          LOCK();
          piVar2 = (int *)((longlong)local_10 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*local_10 + 8))(local_10);
          }
        }
      }
      if (*(longlong *)(param_5 + 0x70) != 0) {
        return 0;
      }
      cVar4 = FUN_18001dbc0(4);
      if (cVar4 != '\0') {
        uVar5 = FUN_18001db50();
        FUN_180015b40(uVar5,4,"[%s@%d] Get byte array result ptr fail, out of memory",
                      "CUserModuleDelegate::GetModuleOutputRstPtrWithType",0x102b);
        return 0xe0000003;
      }
      break;
    case 7:
      uVar5 = FUN_1800f7b90(lVar3,local_58);
      FUN_18001d870(param_5 + 0x80,uVar5);
      if (local_50 != (longlong *)0x0) {
        LOCK();
        plVar1 = local_50 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*local_50)(local_50);
          LOCK();
          piVar2 = (int *)((longlong)local_50 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*local_50 + 8))(local_50);
          }
        }
      }
      if (*(longlong *)(param_5 + 0x80) != 0) {
        return 0;
      }
      cVar4 = FUN_18001dbc0(4);
      if (cVar4 != '\0') {
        uVar5 = FUN_18001db50();
        FUN_180015b40(uVar5,4,"[%s@%d] Get double result ptr fail, out of memory",
                      "CUserModuleDelegate::GetModuleOutputRstPtrWithType",0x1003);
        return 0xe0000003;
      }
      break;
    default:
      cVar4 = FUN_18001dbc0(4);
      if (cVar4 == '\0') {
        return 0xe0000001;
      }
      if (0xf < (ulonglong)param_3[3]) {
        param_3 = (undefined8 *)*param_3;
      }
      uVar5 = FUN_18001db50();
      FUN_180015b40(uVar5,4,"[%s@%d] Unknown [%d] for field name[%s]",
                    "CUserModuleDelegate::GetModuleOutputRstPtrWithType",0x1032,
                    CONCAT44(uVar6,param_2),param_3);
      return 0xe0000001;
    }
    uVar5 = 0xe0000003;
  }
  return uVar5;
}

