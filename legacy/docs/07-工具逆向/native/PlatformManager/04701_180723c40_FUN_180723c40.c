
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180723c40(undefined8 *param_1,undefined8 param_2,longlong *param_3)

{
  char cVar1;
  undefined8 *puVar2;
  undefined1 auStack_1b8 [32];
  undefined8 uStack_198;
  undefined8 uStack_190;
  uint uStack_188;
  undefined1 uStack_180;
  undefined1 uStack_178;
  undefined1 uStack_170;
  undefined1 uStack_168;
  undefined1 uStack_160;
  undefined1 uStack_158;
  undefined8 uStack_148;
  undefined1 auStack_140 [24];
  undefined1 auStack_128 [24];
  undefined *apuStack_110 [2];
  undefined1 auStack_100 [216];
  ulonglong uStack_28;
  
  uStack_148 = 0xfffffffffffffffe;
  uStack_28 = _DAT_1808559e0 ^ (ulonglong)auStack_1b8;
  (**(code **)(*param_3 + 0x30))(param_3);
  cVar1 = *(char *)((longlong)param_1 + 0x1e);
  puVar2 = (undefined8 *)(**(code **)(*param_3 + 0xb0))(param_3,auStack_140);
  uStack_158 = *(undefined1 *)(param_1 + 3);
  uStack_160 = *(undefined1 *)((longlong)param_1 + 0x1d);
  uStack_168 = *(undefined1 *)((longlong)param_1 + 0x1c);
  uStack_170 = *(undefined1 *)((longlong)param_1 + 0x1b);
  uStack_178 = *(undefined1 *)((longlong)param_1 + 0x1a);
  uStack_180 = *(undefined1 *)((longlong)param_1 + 0x19);
  uStack_188 = (uint)(cVar1 == '\0');
  uStack_190 = param_1[2];
  uStack_198 = param_1[1];
  FUN_18071f940(auStack_128,*puVar2,param_2,*param_1);
  FUN_1807239f0(param_1,param_2,param_3,auStack_128);
  FUN_180728d70(auStack_100);
  apuStack_110[0] = &UNK_1807704c0;
  func_0x000180728d20(apuStack_110);
  FUN_180745b60(uStack_28 ^ (ulonglong)auStack_1b8);
  return;
}

