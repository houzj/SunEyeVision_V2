
/* WARNING: Possible PIC construction at 0x0001806523f6: Changing call to branch */
/* WARNING: Possible PIC construction at 0x000180652425: Changing call to branch */
/* WARNING: Removing unreachable block (ram,0x0001806523fb) */
/* WARNING: Removing unreachable block (ram,0x00018065242a) */

void FUN_1806523c0(undefined8 param_1,uint *param_2)

{
  int iVar1;
  uint uVar2;
  uint uVar3;
  
  uVar2 = *param_2;
  *(undefined1 *)((ulonglong)(uVar2 & 0x3f) + 0x18 + (longlong)param_2) = 0x80;
  uVar3 = (uVar2 & 0x3f) + 1;
  iVar1 = -uVar3;
  uVar2 = iVar1 + 0x40;
  if (7 < uVar2) {
    uVar2 = iVar1 + 0x38;
  }
                    /* WARNING: Could not recover jumptable at 0x000180746610. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  memset((longlong)param_2 + (ulonglong)uVar3 + 0x18,0,uVar2);
  return;
}

