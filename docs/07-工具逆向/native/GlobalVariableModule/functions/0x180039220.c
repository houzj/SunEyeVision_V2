// rea decompile_all
// name: FUN_180039220
// address: 0x180039220
// body: available
// range: 0x180039220-0x180039811 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 *
FUN_180039220(undefined8 param_1,undefined8 *param_2,undefined8 param_3,ios_base *param_4,
             char param_5,char *param_6,__uint64 param_7)

{
  undefined8 uVar1;
  char cVar2;
  uint uVar3;
  locale *plVar4;
  facet *this;
  char *pcVar5;
  longlong *plVar6;
  ulonglong uVar7;
  __int64 _Var8;
  ulonglong uVar9;
  undefined8 *puVar10;
  char *pcVar11;
  undefined8 local_res18;
  undefined1 auStackY_138 [32];
  __uint64 local_100;
  char *local_f8;
  longlong local_e8;
  int local_e0;
  longlong local_d0;
  longlong local_a0;
  longlong local_98;
  longlong local_90;
  undefined8 local_88;
  undefined8 local_80;
  undefined8 local_78;
  undefined8 local_70;
  undefined8 local_68;
  undefined8 local_60;
  undefined8 local_58;
  basic_string<char,std::char_traits<char>,std::allocator<char>_> local_50 [32];
  basic_string<char,std::char_traits<char>,std::allocator<char>_> local_30 [32];
  ulonglong local_10;
  
  local_88 = 0xfffffffffffffffe;
  local_10 = DAT_180067000 ^ (ulonglong)auStackY_138;
  if ((param_7 == 0) || ((*param_6 != '+' && (*param_6 != '-')))) {
    local_e0 = 0;
  }
  else {
    local_e0 = 1;
  }
  local_100 = (__uint64)local_e0;
  uVar3 = std::ios_base::flags(param_4);
  if (((((uVar3 & 0xe00) == 0x800) && (local_100 + 2 <= param_7)) && (param_6[local_100] == '0')) &&
     ((param_6[local_100 + 1] == 'x' || (param_6[local_100 + 1] == 'X')))) {
    local_100 = local_100 + 2;
  }
  plVar4 = (locale *)std::ios_base::getloc(param_4);
  this = FUN_18003f550(plVar4);
  FUN_18001b2d0(&local_98);
  std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::
  basic_string<char,std::char_traits<char>,std::allocator<char>_>(local_50,param_7,'\0');
  pcVar5 = std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::operator[]
                     (local_50,0);
  pcVar11 = param_6 + param_7;
  std::ctype<char>::widen((ctype<char> *)this,param_6,pcVar11,pcVar5);
  plVar6 = (longlong *)std::ios_base::getloc(param_4);
  plVar6 = FUN_18003fd20(plVar6);
  FUN_18001b2d0(&local_a0);
  FUN_18003b430(plVar6,local_30,pcVar11,pcVar5);
  local_f8 = std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::operator[]
                       (local_30,0);
  if ((*local_f8 != '\x7f') && ('\0' < *local_f8)) {
    cVar2 = FUN_18003b410(plVar6);
    while (((*local_f8 != '\x7f' && ('\0' < *local_f8)) &&
           ((ulonglong)(longlong)*local_f8 < param_7 - local_100))) {
      param_7 = param_7 - (longlong)*local_f8;
      std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::insert
                (local_50,param_7,1,cVar2);
      if ('\0' < local_f8[1]) {
        local_f8 = local_f8 + 1;
      }
    }
  }
  uVar7 = FUN_180003ee0((longlong)local_50);
  _Var8 = std::ios_base::width(param_4);
  if ((_Var8 < 1) || (uVar9 = std::ios_base::width(param_4), uVar9 <= uVar7)) {
    local_d0 = 0;
  }
  else {
    _Var8 = std::ios_base::width(param_4);
    local_d0 = _Var8 - uVar7;
  }
  local_e8 = local_d0;
  uVar3 = std::ios_base::flags(param_4);
  uVar3 = uVar3 & 0x1c0;
  if ((uVar3 == 0x40) || (uVar3 == 0x100)) {
    if (uVar3 == 0x100) {
      pcVar5 = std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::operator[]
                         (local_50,0);
      puVar10 = FUN_180039820(param_1,&local_58,param_3,pcVar5,local_100);
      puVar10 = FUN_1800398a0(param_1,&local_80,*puVar10,param_5,local_d0);
      local_res18 = *puVar10;
      local_e8 = 0;
    }
    else {
      pcVar5 = std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::operator[]
                         (local_50,0);
      puVar10 = FUN_180039820(param_1,&local_78,param_3,pcVar5,local_100);
      local_res18 = *puVar10;
    }
  }
  else {
    puVar10 = FUN_1800398a0(param_1,&local_60,param_3,param_5,local_d0);
    uVar1 = *puVar10;
    local_e8 = 0;
    pcVar5 = std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::operator[]
                       (local_50,0);
    puVar10 = FUN_180039820(param_1,&local_70,uVar1,pcVar5,local_100);
    local_res18 = *puVar10;
  }
  local_90 = uVar7 - local_100;
  pcVar5 = std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::operator[]
                     (local_50,local_100);
  puVar10 = FUN_180039820(param_1,&local_68,local_res18,pcVar5,local_90);
  uVar1 = *puVar10;
  std::ios_base::width(param_4,0);
  FUN_1800398a0(param_1,param_2,uVar1,param_5,local_e8);
  ~basic_string<>(local_30);
  ~basic_string<>(local_50);
  return param_2;
}

