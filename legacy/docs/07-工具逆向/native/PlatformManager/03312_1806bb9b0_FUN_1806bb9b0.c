
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806bb9b0(longlong param_1,longlong param_2)

{
  longlong *plVar1;
  longlong *plVar2;
  longlong lVar3;
  code *pcVar4;
  longlong lVar5;
  undefined8 uVar6;
  undefined8 uVar7;
  undefined1 auStack_a8 [32];
  undefined1 auStack_88 [8];
  longlong lStack_80;
  longlong *plStack_78;
  longlong alStack_70 [2];
  undefined1 auStack_60 [64];
  ulonglong uStack_20;
  
  alStack_70[1] = 0xfffffffffffffffe;
  uStack_20 = _DAT_1808559e0 ^ (ulonglong)auStack_a8;
  plVar1 = (longlong *)(param_1 + 0x48);
  alStack_70[0] = param_2;
  func_0x0001806e5a40(plVar1);
  plVar2 = (longlong *)(param_1 + 0x50);
  FUN_1806bfee0(plVar2,&plStack_78,alStack_70);
  if ((plStack_78 == (longlong *)*plVar2) || (plStack_78[3] == 0)) {
    func_0x0001806e5b40(plVar1);
    lVar3 = *(longlong *)(*(longlong *)(param_2 + 0x10) + 0x10);
    lVar5 = FUN_1806e3830();
    if (lVar3 == lVar5) {
      plStack_78 = (longlong *)**(undefined8 **)(param_2 + 0x10);
      if (0xf < (ulonglong)plStack_78[3]) {
        plStack_78 = (longlong *)*plStack_78;
      }
      FUN_1806e3900(param_1 + 8,&lStack_80,&plStack_78);
      if ((lStack_80 == *(longlong *)(param_1 + 8)) ||
         (pcVar4 = *(code **)(lStack_80 + 0x18), pcVar4 == (code *)0x0)) {
        auStack_88[0] = 0;
        uVar6 = func_0x0001806e5510(auStack_60,2,&UNK_180762470,0x16e);
        uVar7 = **(undefined8 **)(param_2 + 0x10);
        uVar6 = FUN_1806e5700(uVar6,&UNK_180762618);
        uVar7 = FUN_1806e5640(uVar6,uVar7);
        func_0x0001806e5630(auStack_88,uVar7);
        FUN_1806e55d0(auStack_60);
      }
      else {
        plStack_78 = plVar1;
        func_0x0001806e5a40(plVar1);
        FUN_1806bfee0(plVar2,&lStack_80,alStack_70);
        if ((lStack_80 == *plVar2) || (*(longlong *)(lStack_80 + 0x18) == 0)) {
          (*pcVar4)(**(undefined8 **)(param_2 + 0x10));
          FUN_1806bfee0(plVar2,&lStack_80,alStack_70);
          if ((lStack_80 == *plVar2) || (*(longlong *)(lStack_80 + 0x18) == 0)) {
            auStack_88[0] = 0;
            uVar6 = func_0x0001806e5510(auStack_60,2,&UNK_180762470,0x17f);
            uVar7 = *(undefined8 *)(param_2 + 8);
            uVar6 = FUN_1806e5700(uVar6,&UNK_180762658);
            uVar6 = FUN_1806e5700(uVar6,&UNK_180762690);
            uVar7 = FUN_1806e5640(uVar6,uVar7);
            func_0x0001806e5630(auStack_88,uVar7);
            FUN_1806e55d0(auStack_60);
          }
        }
        func_0x0001806e5b40(plVar1);
      }
    }
  }
  else {
    func_0x0001806e5b40(plVar1);
  }
  FUN_180745b60(uStack_20 ^ (ulonglong)auStack_a8);
  return;
}

