
void FUN_1805a3bc0(undefined8 param_1,longlong param_2)

{
  longlong *plVar1;
  longlong *plVar2;
  
  plVar1 = *(longlong **)(param_2 + 0x28);
  plVar2 = (longlong *)*plVar1;
  *plVar1 = (longlong)plVar1;
  *(longlong *)(*(longlong *)(param_2 + 0x28) + 8) = *(longlong *)(param_2 + 0x28);
  *(undefined8 *)(param_2 + 0x30) = 0;
  if (plVar2 != *(longlong **)(param_2 + 0x28)) {
    do {
      plVar2 = (longlong *)*plVar2;
      __3_YAXPEAX_Z();
    } while (plVar2 != (longlong *)*(longlong *)(param_2 + 0x28));
  }
  __3_YAXPEAX_Z(*(undefined8 *)(param_2 + 0x28));
                    /* WARNING: Could not recover jumptable at 0x0001805a3c19. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  __3_YAXPEAX_Z(param_2);
  return;
}

