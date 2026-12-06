// rea decompile_all
// name: FUN_18000b0d0
// address: 0x18000b0d0
// body: available
// range: 0x18000b0d0-0x18000b47f inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x18000b1d6 with no resolved callee; its no-return basis is unknown.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB scommunication.pdb (GUID 841ccbd4-0ebd-4a53-a04c-611dd105972e, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

ulonglong * FUN_18000b0d0(ulonglong *param_1)

{
  code *pcVar1;
  int iVar2;
  HMODULE pHVar3;
  HANDLE pvVar4;
  ulonglong *puVar5;
  wchar_t *pwVar6;
  codecvt<wchar_t,char,int> *this;
  ulonglong uVar7;
  undefined8 *puVar8;
  wchar_t *pwVar9;
  facet *pfVar10;
  codecvt<wchar_t,char,int> *pcVar11;
  undefined8 uVar12;
  undefined1 auStack_328 [32];
  undefined4 local_308;
  void *local_300 [3];
  ulonglong local_2e8;
  codecvt<wchar_t,char,int> *local_2e0;
  ulonglong *local_2d8;
  undefined8 local_2d0;
  wchar_t local_2c8;
  undefined6 uStack_2c6;
  facet *local_2b8;
  ulonglong local_2b0;
  undefined **local_2a8 [2];
  _Locimp *local_298;
  undefined1 local_290;
  undefined7 uStack_28f;
  undefined8 local_280;
  ulonglong local_278;
  undefined2 local_270;
  undefined6 uStack_26e;
  undefined8 local_260;
  ulonglong local_258;
  undefined2 local_24c;
  undefined1 local_24a;
  short local_238;
  undefined1 local_236 [526];
  ulonglong local_28;
  
  local_2d0 = 0xfffffffffffffffe;
  local_28 = DAT_18001c000 ^ (ulonglong)auStack_328;
  pcVar11 = (codecvt<wchar_t,char,int> *)0x0;
  local_308 = 0;
  param_1[3] = 0xf;
  param_1[2] = 0;
  *(undefined1 *)param_1 = 0;
  local_2d8 = param_1;
  FUN_180006840(param_1,&PTR_180010590,0);
  local_308 = 1;
  local_238 = 0;
  memset(local_236,0,0x206);
  pHVar3 = GetModuleHandleW(L"scommunication.dll");
  pvVar4 = GetCurrentProcess();
  iVar2 = K32GetModuleFileNameExW(pvVar4,pHVar3,&local_238,0x104);
  if (iVar2 == 0) {
    return param_1;
  }
  local_2b0 = 7;
  local_2b8 = (facet *)0x0;
  local_2c8 = L'\0';
  pfVar10 = (facet *)pcVar11;
  if (local_238 != 0) {
    pfVar10 = (facet *)0xffffffffffffffff;
    do {
      pfVar10 = pfVar10 + 1;
    } while (*(short *)(local_236 + (longlong)pfVar10 * 2 + -2) != 0);
  }
  if ((facet *)0x7ffffffffffffffe < pfVar10) {
    std::_Xlength_error("string too long");
    pcVar1 = (code *)swi(3);
    puVar5 = (ulonglong *)(*pcVar1)();
    return puVar5;
  }
  if (pfVar10 < (facet *)0x8) {
    if (pfVar10 == (facet *)0x0) {
      local_2b8 = (facet *)0x0;
      local_2c8 = L'\0';
      goto LAB_18000b202;
    }
  }
  else {
    FUN_18000c1d0((undefined8 *)&local_2c8,(ulonglong)pfVar10,0);
LAB_18000b202:
    if (pfVar10 == (facet *)0x0) goto LAB_18000b24e;
  }
  pwVar9 = (wchar_t *)CONCAT62(uStack_2c6,local_2c8);
  pwVar6 = &local_2c8;
  if (7 < local_2b0) {
    pwVar6 = pwVar9;
  }
  if (pfVar10 != (facet *)0x0) {
    memcpy(pwVar6,&local_238,(longlong)pfVar10 * 2);
    pwVar9 = (wchar_t *)CONCAT62(uStack_2c6,local_2c8);
  }
  pwVar6 = &local_2c8;
  if (7 < local_2b0) {
    pwVar6 = pwVar9;
  }
  local_2b8 = pfVar10;
  pwVar6[(longlong)pfVar10] = L'\0';
LAB_18000b24e:
  memset(local_2a8,0,0x68);
  local_2a8[0] = std::
                 wstring_convert<std::codecvt_utf8<wchar_t,1114111,0>,wchar_t,std::allocator<wchar_t>,std::allocator<char>_>
                 ::vftable;
  local_298 = std::locale::_Init(true);
  local_278 = 0xf;
  local_280 = 0;
  local_290 = 0;
  local_258 = 7;
  local_260 = 0;
  local_270 = 0;
  local_24c = 0;
  local_24a = 0;
  this = operator_new(0x40);
  local_2e0 = this;
  if (this != (codecvt<wchar_t,char,int> *)0x0) {
    std::codecvt<wchar_t,char,int>::codecvt<wchar_t,char,int>(this,0);
    *(undefined ***)this = std::codecvt_utf8<wchar_t,1114111,0>::vftable;
    pcVar11 = this;
  }
  FUN_18000b9a0((longlong)local_2a8,(facet *)pcVar11);
  puVar5 = (ulonglong *)FUN_18000b520((longlong)local_2a8,(longlong *)local_300,&local_2c8);
  if (param_1 != puVar5) {
    if (0xf < param_1[3]) {
      operator_delete((void *)*param_1);
    }
    param_1[3] = 0xf;
    param_1[2] = 0;
    *(undefined1 *)param_1 = 0;
    FUN_18000bfa0(param_1,puVar5);
  }
  if (0xf < local_2e8) {
    operator_delete(local_300[0]);
  }
  uVar7 = FUN_180005980(param_1,"scommunication.dll",0xffffffffffffffff,0x12);
  if (uVar7 == 0xffffffffffffffff) {
    param_1[2] = 0;
    puVar5 = param_1;
    if (0xf < param_1[3]) {
      puVar5 = (ulonglong *)*param_1;
    }
    *(undefined1 *)puVar5 = 0;
  }
  else {
    uVar12 = 0xffffffffffffffff;
    uVar7 = FUN_180005980(param_1,"scommunication.dll",0xffffffffffffffff,0x12);
    puVar5 = (ulonglong *)FUN_1800056b0((longlong *)param_1,(longlong *)local_300,uVar12,uVar7);
    if (param_1 != puVar5) {
      if (0xf < param_1[3]) {
        operator_delete((void *)*param_1);
      }
      param_1[3] = 0xf;
      param_1[2] = 0;
      *(undefined1 *)param_1 = 0;
      FUN_18000bfa0(param_1,puVar5);
    }
    if (0xf < local_2e8) {
      operator_delete(local_300[0]);
    }
  }
  local_2a8[0] = std::
                 wstring_convert<std::codecvt_utf8<wchar_t,1114111,0>,wchar_t,std::allocator<wchar_t>,std::allocator<char>_>
                 ::vftable;
  if (7 < local_258) {
    operator_delete((void *)CONCAT62(uStack_26e,local_270));
  }
  local_258 = 7;
  local_260 = 0;
  local_270 = 0;
  if (0xf < local_278) {
    operator_delete((void *)CONCAT71(uStack_28f,local_290));
  }
  local_278 = 0xf;
  local_280 = 0;
  local_290 = 0;
  if ((local_298 != (_Locimp *)0x0) &&
     (puVar8 = (undefined8 *)(**(code **)(*(longlong *)local_298 + 0x10))(),
     puVar8 != (undefined8 *)0x0)) {
    (**(code **)*puVar8)(puVar8,1);
  }
  if (7 < local_2b0) {
    operator_delete((void *)CONCAT62(uStack_2c6,local_2c8));
  }
  return param_1;
}

