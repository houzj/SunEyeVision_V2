
void FUN_1805a5e50(undefined8 *param_1)

{
  undefined8 *puVar1;
  undefined1 auStackX_8 [8];
  
  *param_1 = &UNK_1807cdae8;
  param_1[0x2c] = &UNK_1807e9900;
  puVar1 = (undefined8 *)param_1[0x32];
  FUN_18059fb00(param_1 + 0x32,auStackX_8,*puVar1,puVar1);
  __3_YAXPEAX_Z(param_1[0x32]);
  DeleteCriticalSection(param_1 + 0x2d);
  *param_1 = &UNK_1807cd550;
  *param_1 = &UNK_1807cc520;
  if (param_1[0x28] != 0) {
    CloseHandle();
    param_1[0x28] = 0;
  }
  if (param_1[0x26] != 0) {
    CloseHandle();
    param_1[0x26] = 0;
  }
  if (0xf < (ulonglong)param_1[0x25]) {
    __3_YAXPEAX_Z(param_1[0x22]);
  }
  param_1[0x25] = 0xf;
  param_1[0x24] = 0;
  *(undefined1 *)(param_1 + 0x22) = 0;
  if (0xf < (ulonglong)param_1[0x21]) {
    __3_YAXPEAX_Z(param_1[0x1e]);
  }
  param_1[0x21] = 0xf;
  param_1[0x20] = 0;
  *(undefined1 *)(param_1 + 0x1e) = 0;
  if (0xf < (ulonglong)param_1[0x1c]) {
    __3_YAXPEAX_Z(param_1[0x19]);
  }
  param_1[0x1c] = 0xf;
  param_1[0x1b] = 0;
  *(undefined1 *)(param_1 + 0x19) = 0;
  if (0xf < (ulonglong)param_1[0x16]) {
    __3_YAXPEAX_Z(param_1[0x13]);
  }
  param_1[0x16] = 0xf;
  param_1[0x15] = 0;
  *(undefined1 *)(param_1 + 0x13) = 0;
  if (0xf < (ulonglong)param_1[0xe]) {
    __3_YAXPEAX_Z(param_1[0xb]);
  }
  param_1[0xe] = 0xf;
  param_1[0xd] = 0;
  *(undefined1 *)(param_1 + 0xb) = 0;
  if (0xf < (ulonglong)param_1[9]) {
    __3_YAXPEAX_Z(param_1[6]);
  }
  param_1[9] = 0xf;
  param_1[8] = 0;
  *(undefined1 *)(param_1 + 6) = 0;
  if (0xf < (ulonglong)param_1[5]) {
    __3_YAXPEAX_Z(param_1[2]);
  }
  param_1[5] = 0xf;
  param_1[4] = 0;
  *(undefined1 *)(param_1 + 2) = 0;
  return;
}

