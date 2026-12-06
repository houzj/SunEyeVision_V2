
void FUN_180758ed0(undefined8 param_1,longlong param_2,undefined8 param_3,undefined8 param_4)

{
  longlong *plVar1;
  code *pcVar2;
  longlong lVar3;
  longlong lVar4;
  
  func_0x000180745cac(*(undefined8 *)(param_2 + 0x50));
  lVar3 = 0;
  func_0x0001807464e2(0);
  func_0x000180745cac(*(undefined8 *)(lVar3 + 0x50));
  lVar3 = 0;
  func_0x0001807464e2(0);
  func_0x000180745cac(*(undefined8 *)(lVar3 + 0x50));
  lVar4 = 0;
  func_0x0001807464e2(0);
  plVar1 = *(longlong **)(lVar4 + 0x58);
  *(longlong *)plVar1[1] = *plVar1;
  *(longlong *)(*plVar1 + 8) = plVar1[1];
  plVar1 = (longlong *)(*(longlong *)(lVar4 + 0x40) + 8);
  *plVar1 = *plVar1 + -1;
  func_0x000180745cac();
  func_0x0001807464e2(0,0,param_3,param_4,lVar3);
  pcVar2 = (code *)swi(3);
  (*pcVar2)();
  return;
}

