source 'https://github.com/affise/affise-podspecs.git'
source 'https://cdn.cocoapods.org/'

platform :ios, '12.0'

target 'UnityFramework' do
   pod 'AffiseInternal', '1.7.20'
   
end

target 'Unity-iPhone' do
end

use_frameworks! :linkage => :static
