
undefined8 FUN_18014f600(longlong *param_1,longlong *param_2,undefined8 param_3,undefined8 param_4)

{
  longlong lVar1;
  facet *this;
  undefined8 uVar2;
  char *pcVar3;
  facet *pfVar4;
  facet *pfVar5;
  undefined8 uVar6;
  _Locinfo local_80 [104];
  
  uVar6 = 0xfffffffffffffffe;
  pfVar4 = (facet *)0x0;
  if (*param_1 == 0) {
    this = operator_new(0x30);
    pfVar5 = pfVar4;
    if (this != (facet *)0x0) {
      lVar1 = *param_2;
      if (lVar1 == 0) {
        pcVar3 = "";
      }
      else {
        pcVar3 = *(char **)(lVar1 + 0x28);
        if (pcVar3 == (char *)0x0) {
          pcVar3 = (char *)(lVar1 + 0x30);
        }
      }
      uVar2 = std::_Locinfo::_Locinfo(local_80,pcVar3);
      pfVar4 = (facet *)0x1;
      std::locale::facet::facet(this,0);
      *(undefined ***)this = std::numpunct<wchar_t>::vftable;
      FUN_18014f4b0(this,uVar2,param_3,param_4,uVar6);
      pfVar5 = this;
    }
    *param_1 = (longlong)pfVar5;
    if (pfVar4 != (facet *)0x0) {
      std::_Locinfo::~_Locinfo(local_80);
    }
  }
  return 4;
}

