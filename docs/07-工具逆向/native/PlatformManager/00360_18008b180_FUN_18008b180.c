
void FUN_18008b180(undefined8 param_1,short *param_2)

{
  int iVar1;
  longlong lVar2;
  undefined4 uStack_68;
  undefined8 uStack_64;
  undefined1 auStack_54 [64];
  short sStack_14;
  undefined8 uStack_10;
  short *psStack_8;
  
  uStack_10 = param_1;
  psStack_8 = param_2;
  func_0x000180746610(&uStack_68,0,0x58);
  func_0x0001807466a6(auStack_54,psStack_8 + 0xe);
  sStack_14 = psStack_8[0x2e];
  if (*psStack_8 == 2) {
    uStack_68 = 2;
    uStack_64 = *(undefined8 *)(psStack_8 + 2);
    lVar2 = func_0x00018074668e(psStack_8 + 6);
    if (lVar2 != 0) {
      iVar1 = func_0x00018074668e(psStack_8 + 6);
      FUN_180085310(uStack_10,0x1002,psStack_8 + 6,iVar1 + 1);
    }
  }
  else if (*psStack_8 == 3) {
    uStack_68 = 1;
    uStack_64 = *(undefined8 *)(psStack_8 + 2);
    func_0x000180746610(auStack_54,0,0x40);
  }
  else if ((((*psStack_8 == 0) || (*psStack_8 == 1)) || (*psStack_8 == 4)) || (*psStack_8 == 5)) {
    uStack_68 = 1;
    func_0x0001807466a6(auStack_54,psStack_8 + 0xe);
    sStack_14 = psStack_8[0x2e];
  }
  FUN_180085310(uStack_10,0x103,&uStack_68,0x58);
  return;
}

