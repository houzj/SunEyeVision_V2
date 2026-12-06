
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806f57b0(longlong *param_1,undefined8 *param_2)

{
  int iVar1;
  undefined4 uVar2;
  undefined8 uVar3;
  undefined8 *puVar4;
  longlong lVar5;
  ulonglong uVar6;
  longlong lVar7;
  undefined1 auStack_88 [32];
  undefined1 auStack_68 [8];
  undefined8 uStack_60;
  undefined1 auStack_58 [56];
  ulonglong uStack_20;
  
  uStack_60 = 0xfffffffffffffffe;
  uStack_20 = _DAT_1808559e0 ^ (ulonglong)auStack_88;
  uVar3 = param_2[2];
  iVar1 = (**(code **)(*param_1 + 0x58))();
  if (iVar1 < 0) {
    auStack_68[0] = 0;
    uVar3 = func_0x0001806e5510(auStack_58,2,&UNK_180769c40,0x126);
    uVar3 = FUN_1806e5700(uVar3,&UNK_180769ec8);
    func_0x0001806e5630(auStack_68,uVar3);
    FUN_1806e55d0(auStack_58);
  }
  else {
    uVar6 = (ulonglong)((int)uVar3 + iVar1);
    if ((ulonglong)param_2[2] < uVar6) {
      FUN_180581f70(param_2,uVar6 - param_2[2],0);
    }
    else {
      param_2[2] = uVar6;
      puVar4 = param_2;
      if (0xf < (ulonglong)param_2[3]) {
        puVar4 = (undefined8 *)*param_2;
      }
      *(undefined1 *)((longlong)puVar4 + uVar6) = 0;
    }
    if (param_2[2] == 0) {
      param_2 = (undefined8 *)0x0;
    }
    else if (0xf < (ulonglong)param_2[3]) {
      param_2 = (undefined8 *)*param_2;
    }
    lVar7 = (longlong)(int)uVar3 + (longlong)param_2;
    lVar5 = (**(code **)(*param_1 + 0x68))(param_1,lVar7);
    if (lVar5 - lVar7 != (longlong)iVar1) {
      uVar2 = (**(code **)(*param_1 + 0x58))(param_1);
      FUN_1806f5910(iVar1,uVar2,(int)lVar5 - (int)lVar7,param_1);
    }
  }
  FUN_180745b60(uStack_20 ^ (ulonglong)auStack_88);
  return;
}

