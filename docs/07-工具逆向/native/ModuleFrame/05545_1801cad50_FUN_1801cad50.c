
void FUN_1801cad50(undefined8 *param_1,undefined8 *param_2,undefined8 param_3,longlong param_4,
                  longlong param_5,longlong param_6,undefined8 param_7)

{
  char cVar1;
  longlong lVar2;
  undefined8 uVar3;
  longlong local_88;
  undefined8 *local_80;
  undefined8 *local_78;
  longlong local_70;
  undefined8 local_68;
  undefined8 uStack_60;
  undefined8 local_58;
  undefined8 uStack_50;
  undefined8 local_48;
  void *local_40 [5];
  
  if ((param_4 != 0) && (param_5 != 0)) {
    if (param_4 + param_5 == 2) {
      cVar1 = FUN_1801ce380(&param_7,*param_2,*param_1);
      if (cVar1 != '\0') {
        uVar3 = *param_1;
        *param_1 = *param_2;
        *param_2 = uVar3;
        return;
      }
    }
    else if ((param_5 < param_4) || (lVar2 = FUN_1801d5b60(param_6), lVar2 < param_4)) {
      lVar2 = FUN_1801d5b60(param_6);
      if (lVar2 < param_5) {
        if (param_5 < param_4) {
          local_70 = param_4 / 2;
          local_80 = param_1 + local_70;
          local_78 = (undefined8 *)FUN_1801cc350(param_2,param_3,local_80);
          local_88 = (longlong)local_78 - (longlong)param_2 >> 3;
        }
        else {
          local_88 = param_5 / 2;
          local_78 = param_2 + local_88;
          local_80 = (undefined8 *)FUN_1801cdad0(param_1,param_2,local_78,param_7,0);
          local_70 = (longlong)local_80 - (longlong)param_1 >> 3;
        }
        uVar3 = FUN_1801cb1a0(local_80,param_2,local_78,param_4 - local_70,local_88,param_6);
        FUN_1801cad50(param_1,local_80,uVar3,local_70,local_88,param_6,param_7);
        FUN_1801cad50(uVar3,local_78,param_3,param_4 - local_70,param_5 - local_88,param_6,param_7);
      }
      else {
        local_68 = 0;
        uStack_60 = 0;
        local_58 = 0;
        uStack_50 = 0;
        (*(undefined8 **)(param_6 + 0x20))[1] = **(undefined8 **)(param_6 + 0x20);
        local_48 = *(undefined8 *)(param_6 + 0x20);
        FUN_1801ccd50(local_40,param_2,param_3,&local_68);
        if (local_40[0] != (void *)0x0) {
          operator_delete(local_40[0]);
        }
        FUN_1801ccc20(param_1,param_2,**(undefined8 **)(param_6 + 0x20),
                      (*(undefined8 **)(param_6 + 0x20))[1],param_3,param_7);
      }
    }
    else {
      local_68 = 0;
      uStack_60 = 0;
      local_58 = 0;
      uStack_50 = 0;
      (*(undefined8 **)(param_6 + 0x20))[1] = **(undefined8 **)(param_6 + 0x20);
      local_48 = *(undefined8 *)(param_6 + 0x20);
      FUN_1801ccd50(local_40,param_1,param_2,&local_68);
      if (local_40[0] != (void *)0x0) {
        operator_delete(local_40[0]);
      }
      FUN_1801cc980(**(undefined8 **)(param_6 + 0x20),(*(undefined8 **)(param_6 + 0x20))[1],param_2,
                    param_3,param_1,param_7);
    }
  }
  return;
}

