
longlong FUN_180027610(longlong *param_1,longlong param_2)

{
  longlong lVar1;
  longlong lVar2;
  longlong lVar3;
  longlong lVar4;
  longlong lVar5;
  
  lVar1 = (**(code **)(*param_1 + 0x10))();
  lVar2 = (**(code **)(param_1[0xc] + 0x10))(param_1 + 0xc,lVar1 + param_2);
  lVar4 = 0;
  lVar1 = lVar1 + lVar2;
  lVar2 = (param_1[0x1a] - param_1[0x19]) +
          SUB168(SEXT816(-0x7777777777777777) * SEXT816(param_1[0x1a] - param_1[0x19]),8);
  lVar5 = lVar4;
  for (lVar2 = (lVar2 >> 6) - (lVar2 >> 0x3f); lVar2 != 0; lVar2 = lVar2 + -1) {
    lVar3 = (**(code **)(*(longlong *)(param_1[0x19] + lVar5) + 0x10))
                      ((longlong *)(param_1[0x19] + lVar5),lVar1 + param_2);
    lVar5 = lVar5 + 0x78;
    lVar1 = lVar1 + lVar3;
  }
  lVar5 = lVar4;
  for (lVar2 = (param_1[0x1d] - param_1[0x1c]) / 0x68; lVar2 != 0; lVar2 = lVar2 + -1) {
    lVar3 = (**(code **)(*(longlong *)(param_1[0x1c] + lVar5) + 0x10))
                      ((longlong *)(param_1[0x1c] + lVar5),lVar1 + param_2);
    lVar5 = lVar5 + 0x68;
    lVar1 = lVar1 + lVar3;
  }
  lVar2 = (param_1[0x20] - param_1[0x1f]) / 0x12 + (param_1[0x20] - param_1[0x1f] >> 0x3f);
  lVar5 = lVar4;
  for (lVar2 = (lVar2 >> 3) - (lVar2 >> 0x3f); lVar2 != 0; lVar2 = lVar2 + -1) {
    lVar3 = (**(code **)(*(longlong *)(param_1[0x1f] + lVar5) + 0x10))
                      ((longlong *)(param_1[0x1f] + lVar5),lVar1 + param_2);
    lVar5 = lVar5 + 0x90;
    lVar1 = lVar1 + lVar3;
  }
  for (lVar2 = (param_1[0x23] - param_1[0x22]) / 0x70; lVar2 != 0; lVar2 = lVar2 + -1) {
    lVar5 = (**(code **)(*(longlong *)(param_1[0x22] + lVar4) + 0x10))
                      ((longlong *)(param_1[0x22] + lVar4),lVar1 + param_2);
    lVar4 = lVar4 + 0x70;
    lVar1 = lVar1 + lVar5;
  }
  lVar2 = (**(code **)(param_1[0x25] + 0x10))(param_1 + 0x25,lVar1 + param_2);
  lVar5 = (**(code **)(param_1[0x47] + 0x10))(param_1 + 0x47,lVar1 + lVar2 + param_2);
  return lVar5 + lVar1 + lVar2;
}

