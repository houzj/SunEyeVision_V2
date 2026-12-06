
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180644650(longlong *param_1,longlong param_2)

{
  longlong lVar1;
  int iVar2;
  undefined8 *puVar3;
  undefined1 auStack_2a8 [32];
  undefined8 auStack_288 [3];
  ulonglong uStack_270;
  uint uStack_268;
  undefined1 auStack_264 [40];
  undefined1 auStack_23c [548];
  ulonglong uStack_18;
  
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_2a8;
  lVar1 = *param_1;
  if ((lVar1 != 0) && (param_2 != 0)) {
    uStack_268 = 0;
    func_0x000180746610(auStack_264,0,0x24c);
    iVar2 = FindNextFileW(lVar1,&uStack_268);
    if (iVar2 != 0) {
      if ((uStack_268 & 0x10) == 0) {
        if (((char)uStack_268 < '\0') || ((uStack_268 & 0x20) != 0)) {
          *(undefined4 *)(param_2 + 0x200) = 1;
        }
        else {
          *(undefined4 *)(param_2 + 0x200) = 0;
        }
      }
      else {
        *(undefined4 *)(param_2 + 0x200) = 2;
      }
      puVar3 = (undefined8 *)FUN_1806ab720(auStack_288,auStack_23c);
      if (0xf < (ulonglong)puVar3[3]) {
        puVar3 = (undefined8 *)*puVar3;
      }
      _snprintf(param_2,0x1ff,&UNK_1807cb88c,puVar3);
      if (0xf < uStack_270) {
        __3_YAXPEAX_Z(auStack_288[0]);
      }
    }
  }
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_2a8);
  return;
}

