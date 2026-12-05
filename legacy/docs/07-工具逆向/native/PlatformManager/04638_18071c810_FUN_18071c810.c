
void FUN_18071c810(undefined8 *param_1,undefined8 *param_2,undefined8 param_3,longlong param_4,
                  longlong param_5,longlong param_6,undefined8 param_7)

{
  char cVar1;
  longlong lVar2;
  undefined8 uVar3;
  longlong lStack_88;
  undefined8 *puStack_80;
  undefined8 *puStack_78;
  longlong lStack_70;
  undefined8 uStack_68;
  undefined8 uStack_60;
  undefined8 uStack_58;
  undefined8 uStack_50;
  undefined8 uStack_48;
  longlong alStack_40 [5];
  
  if ((param_4 != 0) && (param_5 != 0)) {
    if (param_4 + param_5 == 2) {
      cVar1 = FUN_18071fe70(&param_7,*param_2,*param_1);
      if (cVar1 != '\0') {
        uVar3 = *param_1;
        *param_1 = *param_2;
        *param_2 = uVar3;
        return;
      }
    }
    else if ((param_5 < param_4) || (lVar2 = FUN_1807276a0(param_6), lVar2 < param_4)) {
      lVar2 = FUN_1807276a0(param_6);
      if (lVar2 < param_5) {
        if (param_5 < param_4) {
          lStack_70 = param_4 / 2;
          puStack_80 = param_1 + lStack_70;
          puStack_78 = (undefined8 *)FUN_18071de10(param_2,param_3,puStack_80);
          lStack_88 = (longlong)puStack_78 - (longlong)param_2 >> 3;
        }
        else {
          lStack_88 = param_5 / 2;
          puStack_78 = param_2 + lStack_88;
          puStack_80 = (undefined8 *)FUN_18071f590(param_1,param_2,puStack_78,param_7,0);
          lStack_70 = (longlong)puStack_80 - (longlong)param_1 >> 3;
        }
        uVar3 = FUN_18071cc60(puStack_80,param_2,puStack_78,param_4 - lStack_70,lStack_88,param_6);
        FUN_18071c810(param_1,puStack_80,uVar3,lStack_70,lStack_88,param_6,param_7);
        FUN_18071c810(uVar3,puStack_78,param_3,param_4 - lStack_70,param_5 - lStack_88,param_6,
                      param_7);
      }
      else {
        uStack_68 = 0;
        uStack_60 = 0;
        uStack_58 = 0;
        uStack_50 = 0;
        (*(undefined8 **)(param_6 + 0x20))[1] = **(undefined8 **)(param_6 + 0x20);
        uStack_48 = *(undefined8 *)(param_6 + 0x20);
        FUN_18071e810(alStack_40,param_2,param_3,&uStack_68);
        if (alStack_40[0] != 0) {
          func_0x000180745cac();
        }
        FUN_18071e6e0(param_1,param_2,**(undefined8 **)(param_6 + 0x20),
                      (*(undefined8 **)(param_6 + 0x20))[1],param_3,param_7);
      }
    }
    else {
      uStack_68 = 0;
      uStack_60 = 0;
      uStack_58 = 0;
      uStack_50 = 0;
      (*(undefined8 **)(param_6 + 0x20))[1] = **(undefined8 **)(param_6 + 0x20);
      uStack_48 = *(undefined8 *)(param_6 + 0x20);
      FUN_18071e810(alStack_40,param_1,param_2,&uStack_68);
      if (alStack_40[0] != 0) {
        func_0x000180745cac();
      }
      FUN_18071e440(**(undefined8 **)(param_6 + 0x20),(*(undefined8 **)(param_6 + 0x20))[1],param_2,
                    param_3,param_1,param_7);
    }
  }
  return;
}

