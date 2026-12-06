
int FUN_180153754(undefined8 param_1,longlong param_2,int param_3,undefined8 param_4,
                 undefined8 param_5,int param_6,undefined8 param_7,undefined8 param_8,uint param_9,
                 int *param_10,undefined4 param_11)

{
  int *piVar1;
  int iVar2;
  longlong lVar3;
  int *piVar4;
  longlong lVar5;
  int iVar6;
  longlong alStack_38 [2];
  
  alStack_38[0] = 0;
  if (0x2005c < param_9) {
    return 0x2000009;
  }
  iVar6 = param_6 + 0x200;
  if (param_6 == 0) {
    iVar6 = 0;
  }
  piVar4 = (int *)func_0x000180746094((longlong)iVar6 + 100);
  if (piVar4 != (int *)0x0) {
    piVar1 = piVar4 + 2;
    func_0x000180746604(piVar1,param_4,0x5c);
    func_0x000180746604((longlong)piVar4[0x17] + (longlong)piVar1,param_5,(longlong)param_6);
    piVar4[1] = 0;
    *piVar4 = piVar4[0x16] + 0x5c + piVar4[0x18];
    iVar6 = FUN_180153610(param_1,param_2,param_3,piVar4,piVar1,
                          (longlong)piVar4[0x17] + (longlong)piVar1,piVar4[0x18],iVar6,param_11);
    if ((iVar6 == 0) &&
       (iVar6 = FUN_1801471a0(param_1,alStack_38,param_11), lVar3 = alStack_38[0], iVar6 == 0)) {
      if (alStack_38[0] == 0) {
        iVar6 = 0x2000002;
      }
      else {
        lVar5 = alStack_38[0] + 8;
        if (param_9 < *(uint *)(alStack_38[0] + 0x60)) {
          iVar6 = 7;
        }
        else if (((param_3 != 1) || (param_2 == 0)) ||
                (iVar6 = FUN_1801534c8(param_2,*(int *)(alStack_38[0] + 0x5c) + lVar5,
                                       alStack_38[0] + 0x60), iVar6 == 0)) {
          iVar2 = *(int *)(lVar3 + 0x60);
          func_0x000180746604(param_7,lVar5,0x5c);
          func_0x000180746604(param_8,*(int *)(lVar3 + 0x5c) + lVar5,(longlong)iVar2);
          *param_10 = iVar2;
          if (iVar6 == 0) {
            iVar6 = *(int *)(lVar3 + 0x10);
          }
        }
      }
    }
    func_0x00018074608e(piVar4);
    func_0x00018074608e(alStack_38[0]);
    return iVar6;
  }
  return 3;
}

